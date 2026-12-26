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

public sealed class MathGuardForEachReplacement_MatrixGuards_Tests
{
    [Fact]
    public async Task CodeFix_RewritesSquareMatrixGuard_WhenProcessingLuDecomposition()
    {
        using var workspace = new AdhocWorkspace();
        var document = CreateDocument(workspace, """
            using System;
            using System.Numerics;
            using MathForge.LinearAlgebra.Matrices;
            public static class Consumer
            {
                private static void Check<T>(Matrix<T> matrix) where T : IFloatingPointIeee754<T>
                {
                    if (matrix.Rows != matrix.Columns)
                        throw new ArgumentException("LU factorization requires a square matrix.", nameof(matrix));
                }
                public static void Run() => Check(new Matrix<double>(1, 2));
            }
            """);
        var before = await ReadExceptionAsync(document);
        var diagnostic = Assert.Single(await AnalyzeAsync(document));

        var changed = await ApplyFixAsync(document);
        var after = await ReadExceptionAsync(changed);
        var text = (await changed.GetTextAsync(TestContext.Current.CancellationToken)).ToString();

        Assert.Contains("ThrowIfNotEquals", diagnostic.GetMessage(), StringComparison.Ordinal);
        Assert.Contains("ThrowIfNotEquals(matrix.Rows, matrix.Columns", text, StringComparison.Ordinal);
        Assert.Equal(before?.GetType(), after?.GetType());
        Assert.Equal(before?.Message, after?.Message);
        Assert.Equal(before?.ParamName, after?.ParamName);
    }

    [Theory]
    [InlineData("ArgumentException(\"Matrix elements must be finite.\", nameof(matrix))")]
    [InlineData("ArgumentOutOfRangeException(nameof(matrix))")]
    [InlineData("ArgumentOutOfRangeException(nameof(matrix), (string)null)")]
    [InlineData("ArgumentOutOfRangeException(nameof(matrix), value, \"bad\")")]
    [InlineData("ArgumentException(\"bad\", nameof(value))")]
    public async Task CodeFix_RewritesFiniteMatrixGuard_WhenProcessingLuDecomposition(string exception)
    {
        using var workspace = new AdhocWorkspace();
        var document = CreateDocument(workspace, $$"""
            using System;
            using System.Numerics;
            using MathForge.LinearAlgebra.Matrices;
            public static class Consumer
            {
                private static void Check<T>(Matrix<T> matrix) where T : IFloatingPointIeee754<T>
                {
                    foreach (var value in matrix.AsSpan())
                        if (!T.IsFinite(value))
                            throw new {{exception}};
                }
                public static void Run() => Check(new Matrix<double>(1, 2, new[] { 1.0, double.NaN }));
            }
            """);
        var before = await ReadExceptionAsync(document);
        var diagnostic = Assert.Single(await AnalyzeAsync(document));
        var diagnosticText = (await document.GetTextAsync(TestContext.Current.CancellationToken)).ToString(diagnostic.Location.SourceSpan);

        var changed = await ApplyFixAsync(document);
        var after = await ReadExceptionAsync(changed);
        var text = (await changed.GetTextAsync(TestContext.Current.CancellationToken)).ToString();

        Assert.Equal("foreach", diagnosticText);
        Assert.Contains("ThrowIfAnyNotFinite", diagnostic.GetMessage(), StringComparison.Ordinal);
        Assert.Contains("ThrowIfAnyNotFinite", text, StringComparison.Ordinal);
        Assert.Contains("(matrix.AsSpan()", text, StringComparison.Ordinal);
        Assert.DoesNotContain("foreach", text, StringComparison.Ordinal);
        Assert.Equal(before?.GetType(), after?.GetType());
        Assert.Equal(before?.Message, after?.Message);
        Assert.Equal(before?.ParamName, after?.ParamName);
        Assert.Equal((before as ArgumentOutOfRangeException)?.ActualValue, (after as ArgumentOutOfRangeException)?.ActualValue);
    }

    [Theory]
    [InlineData("Span<double> values", "foreach (ref var value in values)", "if (!double.IsFinite(value)) throw new ArgumentException(\"bad\");")]
    [InlineData("double[] values", "foreach (var value in values)", "if (!double.IsFinite(value)) throw new ArgumentException(\"bad\");")]
    [InlineData("Span<double> values", "foreach (var value in values)", "{ if (!double.IsFinite(value)) throw new ArgumentException(\"bad\"); GC.KeepAlive(value); }")]
    [InlineData("Span<double> values", "foreach (var value in values)", "if (!double.IsFinite(value)) throw new ArgumentException(\"bad\"); else break;")]
    public async Task CodeFix_SkipsReplacement_WhenLoopIsUnsupported(string parameters, string loop, string body)
    {
        using var workspace = new AdhocWorkspace();
        var document = CreateDocument(workspace, $$"""
            using System;
            public static class Consumer
            {
                public static void Check({{parameters}})
                {
                    {{loop}}
                        {{body}}
                }
            }
            """);

        var diagnostics = await AnalyzeAsync(document);

        Assert.DoesNotContain(diagnostics, diagnostic => diagnostic.GetMessage().Contains("ThrowIfAny", StringComparison.Ordinal));
    }
    [Fact]
    public async Task CodeFix_EvaluatesSpanOnceAndThrows_WhenFirstInvalidElementIsFound()
    {
        using var workspace = new AdhocWorkspace();
        var document = CreateDocument(workspace, """
            using System;
            public static class Consumer
            {
                private static int calls;
                private static ReadOnlySpan<double> GetSpan()
                {
                    calls++;
                    return new[] { 1.0, double.PositiveInfinity, double.NaN };
                }

                public static void Run()
                {
                    try
                    {
                        foreach (var value in GetSpan())
                        {
                            if (!double.IsFinite(value))
                                throw new ArgumentOutOfRangeException("values", value, "bad");
                        }
                    }
                    finally
                    {
                        if (calls != 1)
                            throw new Exception("Span expression evaluated incorrectly");
                    }
                }
            }
            """);
        var before = Assert.IsType<ArgumentOutOfRangeException>(await ReadExceptionAsync(document));

        var changed = await ApplyFixAsync(document);
        var after = Assert.IsType<ArgumentOutOfRangeException>(await ReadExceptionAsync(changed));

        Assert.Equal(double.PositiveInfinity, before.ActualValue);
        Assert.Equal(before.ActualValue, after.ActualValue);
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
