using System.Collections.Immutable;
using System.Reflection;
using MathForge.Analyzers;
using MathForge.Numerics.Exceptions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;
using Xunit;

namespace MathForge.Tests.Analyzers.Matching;

public sealed class MathGuardReplacement_CanonicalFallback_Tests
{
    [Theory]
    [InlineData("ArgumentException(\"bad\", nameof(value))")]
    [InlineData("ArgumentException(\"bad\")")]
    [InlineData("ArgumentException((string)null)")]
    [InlineData("ArgumentException(null, \"named\")")]
    [InlineData("ArgumentException(paramName: \"named\", message: \"bad\")")]
    public async Task CodeFix_PreservesArgumentException_WhenConditionIsCompound(string exception)
    {
        using var workspace = new AdhocWorkspace();
        var document = CreateDocument(workspace, $$"""
            using System;
            public static class Consumer
            {
                private static void Check(int value)
                {
                    if (value < 0 && value > -10)
                        throw new {{exception}};
                }
                public static void Run() => Check(-5);
            }
            """);
        var before = await ReadExceptionAsync(document);
        var diagnostics = await AnalyzeAsync(document);

        var after = await ReadExceptionAsync(document);

        Assert.Empty(diagnostics);
        Assert.NotNull(before);
        Assert.NotNull(after);
        Assert.Equal(before.GetType(), after.GetType());
        Assert.Equal(before.ParamName, after.ParamName);
        Assert.Equal(before.Message, after.Message);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task CodeFix_SkipsCompoundCondition_WhenEvaluationHasSideEffects(bool firstResult)
    {
        using var workspace = new AdhocWorkspace();
        var document = CreateDocument(workspace, $$"""
            using System;
            public static class Consumer
            {
                private static int calls;
                private static bool First() { calls = calls * 10 + 1; return {{(firstResult ? "true" : "false")}}; }
                private static bool Second() { calls = calls * 10 + 2; return true; }
                public static void Run()
                {
                    try
                    {
                        if (First() && Second())
                            throw new ArgumentException("bad");
                    }
                    finally
                    {
                        if (calls != {{(firstResult ? "12" : "1")}})
                            throw new Exception("Condition evaluated incorrectly");
                    }
                }
            }
            """);
        var before = await ReadExceptionAsync(document);

        var diagnostics = await AnalyzeAsync(document);

        Assert.Empty(diagnostics);
        Assert.Equal(firstResult, before is not null);
    }

    [Theory]
    [InlineData("ThrowIfInvalidArgument(bool condition, string message, string paramName)")]
    [InlineData("ThrowIfArgumentInvalid(bool condition, string paramName, string message)")]
    [InlineData("ThrowIfArgumentInvalid(bool condition, string message, string paramName)")]
    [InlineData("ThrowIfInvalidArgument(bool condition, string paramName, string message)")]
    public async Task CodeFix_AvoidsUnrelatedBooleanGuards_WhenCanonicalGuardIsMissing(string signature)
    {
        using var workspace = new AdhocWorkspace();
        var systemReferences = new[]
        {
            MetadataReference.CreateFromFile(typeof(object).Assembly.Location),
            MetadataReference.CreateFromFile(Assembly.Load("System.Runtime").Location)
        };
        var helper = CSharpCompilation.Create("MathForge.Mathematics",
            [CSharpSyntaxTree.ParseText($$"""
                namespace MathForge.Numerics.Exceptions;
                public static class MathGuard
                {
                    public static void {{signature}} { }
                }
                """)], systemReferences, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        
        await using var output = new MemoryStream();
        
        var emitted = helper.Emit(output);
        
        Assert.True(emitted.Success, string.Join(Environment.NewLine, emitted.Diagnostics));
       
        var project = workspace.AddProject("Consumer", LanguageNames.CSharp)
            .WithCompilationOptions(new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary))
            .AddMetadataReferences(systemReferences)
            .AddMetadataReference(MetadataReference.CreateFromImage(output.ToArray()));
       
        var document = project.AddDocument("Consumer.cs", SourceText.From("""
            using System;
            public class Consumer
            {
                public void Check(int value)
                {
                    if (value < 0 && value > -10)
                        throw new ArgumentException("bad", nameof(value));
                }
            }
            """));

        var diagnostics = await AnalyzeAsync(document);

        Assert.Empty(diagnostics);
    }
    private static Document CreateDocument(AdhocWorkspace workspace, string source)
    {
        var project = workspace.AddProject("Consumer", LanguageNames.CSharp)
            .WithCompilationOptions(new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary))
            .AddMetadataReference(MetadataReference.CreateFromFile(typeof(object).Assembly.Location))
            .AddMetadataReference(MetadataReference.CreateFromFile(Assembly.Load("System.Runtime").Location))
            .AddMetadataReference(MetadataReference.CreateFromFile(typeof(MathGuard).Assembly.Location));

        return project.AddDocument("Consumer.cs", SourceText.From(source));
    }

    private static async Task<ImmutableArray<Diagnostic>> AnalyzeAsync(Document document)
    {
        var token = TestContext.Current.CancellationToken;
        var compilation = (await document.Project.GetCompilationAsync(token))!;
        
        Assert.DoesNotContain(compilation.GetDiagnostics(token), diagnostic => diagnostic.Severity == DiagnosticSeverity.Error);
        
        return await compilation.WithAnalyzers([new MathGuardAnalyzer()]).GetAnalyzerDiagnosticsAsync(token);
    }

    private static async Task<ArgumentException?> ReadExceptionAsync(Document document)
    {
        var token = TestContext.Current.CancellationToken;
        var compilation = (await document.Project.GetCompilationAsync(token))!;
        
        await using var output = new MemoryStream();
        
        var emitted = compilation.Emit(output, cancellationToken: token);
        
        Assert.True(emitted.Success, string.Join(Environment.NewLine, emitted.Diagnostics));
        
        var assembly = Assembly.Load(output.ToArray());
        var wrapper = Record.Exception(() => assembly.GetType("Consumer")!.GetMethod("Run")!.Invoke(null, null));
       
        return wrapper is null ? null : Assert.IsType<ArgumentException>(Assert.IsType<TargetInvocationException>(wrapper).InnerException, exactMatch: false);
    }
}
