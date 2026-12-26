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

public sealed class MathGuardCondition_ExceptionContracts_Tests
{
    [Theory]
    [InlineData("value == limit", "ArgumentException(\"bad\")", "ThrowIfEquals", "2")]
    [InlineData("limit != value", "ArgumentException(\"bad\", nameof(value))", "ThrowIfNotEquals", "1")]
    [InlineData("limit >= value", "ArgumentException(\"bad\", nameof(value))", "ThrowIfLessThanOrEqual", "1")]
    [InlineData("value > limit", "ArgumentOutOfRangeException(nameof(value), \"bad\")", "ThrowIfGreaterThan", "3")]
    [InlineData("value < 0", "ArgumentOutOfRangeException(nameof(value))", "ThrowIfNegative", "-1")]
    [InlineData("!double.IsFinite(value)", "ArgumentException(\"bad\", nameof(value))", "ThrowIfNotFinite", "double.NaN")]
    [InlineData("value < 0 || value > limit", "ArgumentException(\"bad\", nameof(value))", "ThrowIfOutsideBounds", "double.NaN")]
    [InlineData("value < 0 || value > limit", "ArgumentOutOfRangeException(nameof(value), value, \"bad\")", "ThrowIfOutsideBounds", "3")]
    [InlineData("!(value >= 0 && value <= limit)", "ArgumentException(\"bad\", nameof(value))", "ThrowIfNotInRange", "double.NaN")]
    [InlineData("!interval.Contains(value)", "ArgumentException(\"bad\", nameof(value))", "ThrowIfNotInRange", "3")]
    [InlineData("interval.Contains(value)", "ArgumentOutOfRangeException(nameof(value), \"bad\")", "ThrowIfInRange", "1")]
    [InlineData("!double.IsFinite(value) || value == 0", "ArgumentException(\"bad\", nameof(value))", "ThrowIfNotNonZeroFinite", "0")]
    [InlineData("!double.IsFinite(value) || value < 0 || value > 1", "ArgumentException(\"bad\", nameof(value))", "ThrowIfNotProbability", "double.NaN")]
    [InlineData("value++ == limit", "ArgumentException(\"bad\")", "ThrowIfEquals", "2")]
    [InlineData("Math.Abs(value) == limit", "ArgumentException(\"bad\")", "ThrowIfEquals", "-2")]
    [InlineData("!double.IsFinite(Math.Abs(value))", "ArgumentException(\"bad\")", "ThrowIfNotFinite", "double.NaN")]
    [InlineData("value < 0", "ArgumentOutOfRangeException(null, (string)null)", "ThrowIfNegative", "-1")]
    [InlineData("value < 0", "ArgumentException((string)null)", "ThrowIfNegative", "-1")]
    [InlineData("double.IsNaN(value)", "ArgumentOutOfRangeException(null, (string)null)", "ThrowIfIsNaN", "double.NaN")]
    [InlineData("value < 0", "ArgumentOutOfRangeException(null)", "ThrowIfNegative", "-1")]
    [InlineData("new int[0].Length <= 0", "ArgumentException(\"bad\")", "ThrowIfNegativeOrZero", "1")]
    public async Task CodeFix_PreservesException_WhenSpecificGuardMatches(string condition, string exception, string method, string input)
    {
        using var workspace = new AdhocWorkspace();
        var document = CreateDocument(workspace, $$"""
            using System;
            using MathForge.Intervals;
            public sealed class Consumer
            {
                public static void Check(double value, double limit, Interval<double> interval)
                {
                    if ({{condition}})
                        throw new {{exception}};
                }

                public static void Run() => Check({{input}}, 2, new Interval<double>(0, 2));
            }
            """);
        var before = await ReadExceptionAsync(document);

        var changed = await ApplyFixAsync(document);
        var after = await ReadExceptionAsync(changed);
        var text = (await changed.GetTextAsync(TestContext.Current.CancellationToken)).ToString();

        Assert.Contains(method + "(", text, StringComparison.Ordinal);
        Assert.Equal(before?.GetType(), after?.GetType());
        Assert.Equal(before?.ParamName, after?.ParamName);
        Assert.Equal(before?.Message, after?.Message);
        Assert.Equal((before as ArgumentOutOfRangeException)?.ActualValue, (after as ArgumentOutOfRangeException)?.ActualValue);
    }
    [Fact]
    public async Task CodeFix_EvaluatesOperandsOnceInOrder_WhenRewritingComparison()
    {
        using var workspace = new AdhocWorkspace();
        var document = CreateDocument(workspace, """
            using System;
            public static class Consumer
            {
                private static int calls;
                private static int Left() { calls = calls * 10 + 1; return 7; }
                private static int Right() { calls = calls * 10 + 2; return 7; }

                public static void Run()
                {
                    try
                    {
                        if (Left() == Right())
                            throw new ArgumentException("bad");
                    }
                    catch (ArgumentException)
                    {
                        if (calls != 12)
                            throw new Exception("Operands evaluated incorrectly");
                        throw;
                    }
                }
            }
            """);
        var before = await ReadExceptionAsync(document);

        var changed = await ApplyFixAsync(document);
        var after = await ReadExceptionAsync(changed);
        var text = (await changed.GetTextAsync(TestContext.Current.CancellationToken)).ToString();

        Assert.Contains("ThrowIfEquals(Left(), Right()", text, StringComparison.Ordinal);
        Assert.NotNull(before);
        Assert.NotNull(after);
        Assert.Equal(before.Message, after.Message);
    }
    [Theory]
    [InlineData("value < 0", "new ArgumentOutOfRangeException(nameof(value), value, null)")]
    [InlineData("!double.IsFinite(value)", "new ArgumentOutOfRangeException(null, value, \"bad\")")]
    [InlineData("double.IsNaN(value)", "new ArgumentOutOfRangeException(nameof(value), value, \"bad\")")]
    [InlineData("!double.IsFinite(value) || value < 0 || value > 1", "new ArgumentOutOfRangeException(nameof(value), value, \"bad\")")]
    public async Task CodeFix_SkipsActualValue_WhenEquivalentOverloadIsMissing(string condition, string exception)
    {
        using var workspace = new AdhocWorkspace();
        var document = CreateDocument(workspace, $$"""
            using System;
            public class Consumer
            {
                public void Check(double value)
                {
                    if ({{condition}})
                        throw {{exception}};
                }
            }
            """);

        var diagnostics = await AnalyzeAsync(document);

        Assert.Empty(diagnostics);
    }
    [Fact]
    public async Task CodeFix_RewritesOperands_WhenGenericValuesAreIndexed()
    {
        using var workspace = new AdhocWorkspace();
        var document = CreateDocument(workspace, """
            using System;
            using System.Numerics;
            public static class Consumer
            {
                private static void Check<T>(T[,] matrix) where T : IFloatingPointIeee754<T>
                {
                    if (matrix[0, 1] != matrix[1, 0])
                        throw new ArgumentException("bad");
                }
                public static void Run() => Check(new double[,] {{ 1.0, 2.0 }, { 3.0, 4.0 }});
            }
            """);
        var before = await ReadExceptionAsync(document);

        var changed = await ApplyFixAsync(document);
        var after = await ReadExceptionAsync(changed);
        var text = (await changed.GetTextAsync(TestContext.Current.CancellationToken)).ToString();

        Assert.Contains("ThrowIfNotEquals(matrix[0, 1], matrix[1, 0]", text, StringComparison.Ordinal);
        Assert.NotNull(before);
        Assert.NotNull(after);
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
