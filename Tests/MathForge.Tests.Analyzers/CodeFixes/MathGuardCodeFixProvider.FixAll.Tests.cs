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

namespace MathForge.Tests.Analyzers.CodeFixes;

public sealed class MathGuardCodeFixProvider_FixAll_Tests
{
    [Fact]
    public async Task FixAll_UsesCorrectHelperAndPreservesControlFlow_WhenAliasIsPresent()
    {
        using var workspace = new AdhocWorkspace();
        
        var project = workspace.AddProject("Consumer", LanguageNames.CSharp)
            .WithCompilationOptions(new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary))
            .AddMetadataReference(MetadataReference.CreateFromFile(typeof(object).Assembly.Location))
            .AddMetadataReference(MetadataReference.CreateFromFile(Assembly.Load("System.Runtime").Location))
            .AddMetadataReference(MetadataReference.CreateFromFile(typeof(MathGuard).Assembly.Location));
      
        var document = project.AddDocument("Consumer.cs", SourceText.From("""
            using System;
            using MathGuard = Consumer.Shadow;
            using RangeError = System.ArgumentOutOfRangeException;
            public sealed class Consumer
            {
                public sealed class Shadow { public static void ThrowIfNegative(int x, string name, string message) {} }
                public void Check(bool enabled, int value, int limit)
                {
                    if (enabled)
                    {
                        if (value < 0)
                            throw new RangeError(nameof(value), value, "bad");
                        if (value > limit)
                            throw new RangeError(nameof(value), value, "too high");
                    }
                    if (value++ == limit)
                        throw new RangeError(nameof(value));
                }
            }
            """));
        
        var token = TestContext.Current.CancellationToken;
        var diagnostics = await AnalyzeAsync(document, token);
        var provider = new MathGuardCodeFixProvider();
        var context = new FixAllContext(document, provider, FixAllScope.Document, MathGuardAnalyzer.DiagnosticId, provider.FixableDiagnosticIds, new DocumentDiagnosticProvider(document.Id, diagnostics), token);

        var action = await provider.GetFixAllProvider().GetFixAsync(context);
        var operations = await action!.GetOperationsAsync(token);
        var changed = Assert.Single(operations.OfType<ApplyChangesOperation>()).ChangedSolution.GetDocument(document.Id)!;
        var text = (await changed.GetTextAsync(token)).ToString();
        var remaining = await AnalyzeAsync(changed, token);

        Assert.Equal(3, diagnostics.Length);
        Assert.Empty(remaining);
        Assert.Contains("if (enabled)", text, StringComparison.Ordinal);
        Assert.Contains("ThrowIfNegative(value", text, StringComparison.Ordinal);
        Assert.Contains("ThrowIfGreaterThan(value, limit", text, StringComparison.Ordinal);
        Assert.Contains("ThrowIfEquals(value++, limit", text, StringComparison.Ordinal);
       
        var compilation = (await changed.Project.GetCompilationAsync(token))!;
        var root = (await changed.GetSyntaxRootAsync(token))!;
        var model = compilation.GetSemanticModel(root.SyntaxTree);
        var calls = root.DescendantNodes().OfType<Microsoft.CodeAnalysis.CSharp.Syntax.InvocationExpressionSyntax>()
            .Where(call => call.Expression.ToString().Contains("ThrowIf")).ToArray();
        
        Assert.Equal(3, calls.Length);
        Assert.All(calls, call =>
        {
            var symbol = Assert.IsType<IMethodSymbol>(model.GetSymbolInfo(call, token).Symbol, exactMatch: false);
            Assert.Equal(typeof(MathGuard).FullName, symbol.ContainingType.ToDisplayString());
        });
    }

    [Fact]
    public async Task FixAll_AvoidsOverlappingDiagnostics_WhenLoopContainsScalarGuard()
    {
        using var workspace = new AdhocWorkspace();
      
        var project = workspace.AddProject("Consumer", LanguageNames.CSharp)
            .WithCompilationOptions(new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary))
            .AddMetadataReference(MetadataReference.CreateFromFile(typeof(object).Assembly.Location))
            .AddMetadataReference(MetadataReference.CreateFromFile(Assembly.Load("System.Runtime").Location))
            .AddMetadataReference(MetadataReference.CreateFromFile(typeof(MathGuard).Assembly.Location));
       
        var document = project.AddDocument("Consumer.cs", SourceText.From("""
            using System;
            public static class Consumer
            {
                public static void Check(bool enabled, Span<double> values, int count)
                {
                    if (enabled)
                    {
                        ArgumentOutOfRangeException.ThrowIfZero(count);
                        ArgumentException.ThrowIfNullOrEmpty(nameof(count));
                        if (count < 0)
                            throw new ArgumentException("bad");
                        foreach (var value in values)
                        {
                            if (!double.IsFinite(value))
                                throw new ArgumentException("bad");
                        }
                    }
                }
            }
            """));
        var token = TestContext.Current.CancellationToken;
        var diagnostics = await AnalyzeAsync(document, token);
        var provider = new MathGuardCodeFixProvider();
        var context = new FixAllContext(document, provider, FixAllScope.Document, MathGuardAnalyzer.DiagnosticId,
            provider.FixableDiagnosticIds, new DocumentDiagnosticProvider(document.Id, diagnostics), token);

        var action = await provider.GetFixAllProvider().GetFixAsync(context);
        var operations = await action!.GetOperationsAsync(token);
        var changed = Assert.Single(operations.OfType<ApplyChangesOperation>()).ChangedSolution.GetDocument(document.Id)!;
        var text = (await changed.GetTextAsync(token)).ToString();

        Assert.Equal(4, diagnostics.Length);
        Assert.Equal(1, text.Split("using MathForge.Numerics.Exceptions;").Length - 1);
        Assert.Contains("MathGuard.ThrowIfZero(count);", text, StringComparison.Ordinal);
        Assert.Contains("MathGuard.ThrowIfNullOrEmpty(nameof(count));", text, StringComparison.Ordinal);
        Assert.DoesNotContain("MathGuardExceptionKind", text, StringComparison.Ordinal);
        Assert.DoesNotContain("global::", text, StringComparison.Ordinal);
        Assert.Contains(diagnostics, diagnostic => diagnostic.GetMessage().Contains("ThrowIfAnyNotFinite"));
        Assert.Contains("if (enabled)", text, StringComparison.Ordinal);
        Assert.Contains("ThrowIfNegative", text, StringComparison.Ordinal);
        Assert.Contains("ThrowIfAnyNotFinite", text, StringComparison.Ordinal);
        Assert.DoesNotContain("foreach", text, StringComparison.Ordinal);
        Assert.Empty(await AnalyzeAsync(changed, token));
    }
    
    private static async Task<ImmutableArray<Diagnostic>> AnalyzeAsync(Document document, CancellationToken token)
    {
        var compilation = (await document.Project.GetCompilationAsync(token))!;
        
        Assert.DoesNotContain(compilation.GetDiagnostics(token), diagnostic => diagnostic.Severity == DiagnosticSeverity.Error);
       
        return await compilation.WithAnalyzers([new MathGuardAnalyzer()]).GetAnalyzerDiagnosticsAsync(token);
    }

    private sealed class DocumentDiagnosticProvider(DocumentId id, ImmutableArray<Diagnostic> diagnostics) : FixAllContext.DiagnosticProvider
    {
        public override Task<IEnumerable<Diagnostic>> GetDocumentDiagnosticsAsync(Document document, CancellationToken cancellationToken)
            => Task.FromResult<IEnumerable<Diagnostic>>(document.Id == id ? diagnostics : []);

        public override Task<IEnumerable<Diagnostic>> GetProjectDiagnosticsAsync(Project project, CancellationToken cancellationToken)
            => Task.FromResult<IEnumerable<Diagnostic>>([]);

        public override Task<IEnumerable<Diagnostic>> GetAllDiagnosticsAsync(Project project, CancellationToken cancellationToken)
            => Task.FromResult<IEnumerable<Diagnostic>>(diagnostics);
    }
}
