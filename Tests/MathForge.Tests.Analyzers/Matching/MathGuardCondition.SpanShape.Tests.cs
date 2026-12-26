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

public sealed class MathGuardCondition_SpanShape_Tests
{
    [Theory]
    [InlineData("values.IsEmpty", "ThrowIfEmpty", "0")]
    [InlineData("values.Length == 0", "ThrowIfEmpty", "0")]
    [InlineData("values.Length != expected", "ThrowIfLengthMismatch", "3")]
    public async Task CodeFix_PreservesException_WhenReplacingSpanShapeGuard(string condition, string method, string length)
    {
        using var workspace = new AdhocWorkspace();
        var document = CreateDocument(workspace, $$"""
            using System;
            public static class Consumer
            {
                private static void Check(ReadOnlySpan<int> values, int expected)
                {
                    if ({{condition}})
                        throw new ArgumentException("bad", nameof(values));
                }
                public static void Run() => Check(new int[{{length}}], 2);
            }
            """);
        var before = await ReadExceptionAsync(document);

        var changed = await ApplyFixAsync(document);
        var after = await ReadExceptionAsync(changed);
        var text = (await changed.GetTextAsync(TestContext.Current.CancellationToken)).ToString();

        Assert.Contains(method, text, StringComparison.Ordinal);
        Assert.NotNull(before);
        Assert.NotNull(after);
        Assert.Equal(before.GetType(), after.GetType());
        Assert.Equal(before.ParamName, after.ParamName);
        Assert.Equal(before.Message, after.Message);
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
