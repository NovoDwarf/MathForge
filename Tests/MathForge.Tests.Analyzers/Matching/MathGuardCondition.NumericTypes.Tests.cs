using System.Collections.Immutable;
using System.Reflection;
using MathForge.Analyzers;
using MathForge.Analyzers.CodeFixes;
using MathForge.Numerics.Exceptions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;
using Xunit;

namespace MathForge.Tests.Analyzers.Matching;

public sealed class MathGuardCondition_NumericTypes_Tests
{
    [Theory]
    [InlineData("short", "value < 0", "ThrowIfNegative", "-1")]
    [InlineData("byte", "value == 0", "ThrowIfZero", "0")]
    [InlineData("ushort", "value > 0", "ThrowIfPositive", "1")]
    [InlineData("sbyte", "value <= 0", "ThrowIfNegativeOrZero", "-1")]
    [InlineData("Int128", "value < Int128.Zero", "ThrowIfNegative", "-1")]
    [InlineData("UInt128", "value == UInt128.Zero", "ThrowIfZero", "0")]
    [InlineData("Int128", "Int128.Zero > value", "ThrowIfNegative", "-1")]
    [InlineData("MathForge.Numerics.UInt256", "value == MathForge.Numerics.UInt256.Zero", "ThrowIfZero", "0")]
    [InlineData("Half", "!Half.IsFinite(value)", "ThrowIfNotFinite", "Half.PositiveInfinity")]
    public async Task CodeFix_PreservesBoxedActualValue_WhenRewritingNumericGuard(string type, string condition, string method, string invalidValue)
    {
        using var workspace = new AdhocWorkspace();
        var document = CreateDocument(workspace, $$"""
            using System;
            public sealed class Consumer
            {
                public static void Check({{type}} value)
                {
                    if ({{condition}})
                        throw new ArgumentOutOfRangeException(nameof(value), value, "invalid");
                }

                public static void Run() => Check(({{type}})({{invalidValue}}));
            }
            """);
        var original = await ReadExceptionAsync(document);

        var changed = await ApplyFixAsync(document);
        var replacement = await ReadExceptionAsync(changed);
        var text = (await changed.GetTextAsync(TestContext.Current.CancellationToken)).ToString();

        Assert.Contains(method + "(value", text, StringComparison.Ordinal);
        Assert.Equal(original.ParamName, replacement.ParamName);
        Assert.Equal(original.ActualValue, replacement.ActualValue);
        Assert.Equal(original.Message, replacement.Message);
    }

    [Theory]
    [InlineData("short value, int bound", "value < bound")]
    [InlineData("ref short value", "value < 0")]
    [InlineData("short value", "(int)value < 0")]
    public async Task CodeFix_SkipsComparison_WhenTypesAreUnsafeOrDifferent(string parameters, string condition)
    {
        using var workspace = new AdhocWorkspace();
        var document = CreateDocument(workspace, $$"""
            using System;
            public class Consumer
            {
                public void Check({{parameters}})
                {
                    if ({{condition}})
                        throw new ArgumentOutOfRangeException(nameof(value), value, "invalid");
                }
            }
            """);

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

    private static async Task<Document> ApplyFixAsync(Document document)
    {
        var token = TestContext.Current.CancellationToken;
        var diagnostic = Assert.Single(await AnalyzeAsync(document));
        var actions = new List<CodeAction>();
        
        await new MathGuardCodeFixProvider().RegisterCodeFixesAsync(new CodeFixContext(document, diagnostic, (action, _) => actions.Add(action), token));
        
        var operations = await Assert.Single(actions, action => action.EquivalenceKey == (actions.Count == 1 ? "MFA001" : "MFA001.PreserveException")).GetOperationsAsync(token);
        var changed = Assert.Single(operations.OfType<ApplyChangesOperation>()).ChangedSolution.GetDocument(document.Id)!;
       
        Assert.Empty(await AnalyzeAsync(changed));
        
        return changed;
    }

    private static async Task<ArgumentOutOfRangeException> ReadExceptionAsync(Document document)
    {
        var token = TestContext.Current.CancellationToken;
        var compilation = (await document.Project.GetCompilationAsync(token))!;
        
        await using var output = new MemoryStream();
       
        var emitted = compilation.Emit(output, cancellationToken: token);
        
        Assert.True(emitted.Success, string.Join(Environment.NewLine, emitted.Diagnostics));
        var assembly = Assembly.Load(output.ToArray());
        var wrapper = Assert.Throws<TargetInvocationException>(() => assembly.GetType("Consumer")!.GetMethod("Run")!.Invoke(null, null));
        
        return Assert.IsType<ArgumentOutOfRangeException>(wrapper.InnerException);
    }
}
