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

public sealed class MathGuardArgumentOrderReplacement_ArgumentOrder_Tests
{
    [Theory]
    [InlineData("MathGuard.ThrowIfNegative(value, \"Value must not be negative.\");", "message: \"Value must not be negative.\"")]
    [InlineData("MathGuard.ThrowIfNegative(value, \"Value must not be negative.\", nameof(value));", "nameof(value), \"Value must not be negative.\"")]
    public async Task CodeFix_CorrectsMessage_WhenArgumentsAreClearlyMisplaced(string guard, string expected)
    {
        using var workspace = new AdhocWorkspace();
        var document = CreateDocument(workspace, $$"""
            using System;
            using MathForge.Numerics.Exceptions;
            public static class Consumer
            {
                public static void Run()
                {
                    int value = -1;
                    {{guard}}
                }
            }
            """);
        var diagnostic = Assert.Single(await AnalyzeAsync(document));

        var changed = await ApplyFixAsync(document);
        var exception = Assert.IsType<ArgumentOutOfRangeException>(await ReadExceptionAsync(changed));
        var text = (await changed.GetTextAsync(TestContext.Current.CancellationToken)).ToString();

        Assert.Equal(MathGuardAnalyzer.ArgumentOrderDiagnosticId, diagnostic.Id);
        Assert.Contains(expected, text, StringComparison.Ordinal);
        Assert.Equal("value", exception.ParamName);
        Assert.StartsWith("Value must not be negative.", exception.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("MathGuard.ThrowIfNegative(value, paramName: \"Custom full name.\");")]
    [InlineData("MathGuard.ThrowIfNegative(value, \"custom label\");")]
    [InlineData("MathGuard.ThrowIfNegative(value, nameof(value), \"invalid\");")]
    [InlineData("MathGuard.ThrowIfNegative(value, \"Full name.\", \"Custom message\");")]
    public async Task CodeFix_LeavesParameterNameUnchanged_WhenExplicitOrAmbiguous(string guard)
    {
        using var workspace = new AdhocWorkspace();
        var document = CreateDocument(workspace, $$"""
            using MathForge.Numerics.Exceptions;
            public static class Consumer
            {
                public static void Run()
                {
                    int value = -1;
                    {{guard}}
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
        
        var operations = await Assert.Single(actions).GetOperationsAsync(token);
        var changed = Assert.Single(operations.OfType<ApplyChangesOperation>()).ChangedSolution.GetDocument(document.Id)!;
       
        Assert.Empty(await AnalyzeAsync(changed));
        
        return changed;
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
