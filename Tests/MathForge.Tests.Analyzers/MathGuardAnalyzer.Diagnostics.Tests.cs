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

namespace MathForge.Tests.Analyzers;

public sealed class MathGuardAnalyzer_Diagnostics_Tests
{
    [Theory]
    [InlineData("x < 0", "ThrowIfNegative(x, nameof(x), \"invalid\")")]
    [InlineData("x <= limit", "ThrowIfLessThanOrEqual(x, limit, nameof(x), \"invalid\")")]
    [InlineData("!double.IsFinite(x)", "ThrowIfNotFinite(x, nameof(x), \"invalid\")")]
    [InlineData("x <= 0", "ThrowIfNegativeOrZero(x, nameof(x), \"invalid\")")]
    [InlineData("0 < x", "ThrowIfPositive(x, nameof(x), \"invalid\")")]
    [InlineData("x >= 0", "ThrowIfPositiveOrZero(x, nameof(x), \"invalid\")")]
    [InlineData("x == 0", "ThrowIfZero(x, nameof(x), \"invalid\")")]
    [InlineData("x != 0", "ThrowIfNotZero(x, nameof(x), \"invalid\")")]
    [InlineData("x == limit", "ThrowIfEquals(x, limit, nameof(x), \"invalid\")")]
    [InlineData("limit != x", "ThrowIfNotEquals(x, limit, nameof(x), \"invalid\")")]
    [InlineData("limit > x", "ThrowIfLessThan(x, limit, nameof(x), \"invalid\")")]
    [InlineData("limit < x", "ThrowIfGreaterThan(x, limit, nameof(x), \"invalid\")")]
    [InlineData("x >= limit", "ThrowIfGreaterThanOrEqual(x, limit, nameof(x), \"invalid\")")]
    [InlineData("double.IsInfinity(x)", "ThrowIfIsInfinity(x, nameof(x), \"invalid\")")]
    [InlineData("!double.IsInteger(x)", "ThrowIfNotInteger(x, nameof(x), \"invalid\")")]
    [InlineData("!double.IsFinite(x) || x <= 0", "ThrowIfNotPositiveFinite(x, nameof(x), \"invalid\")")]
    [InlineData("!double.IsFinite(x) || x < 0", "ThrowIfNotNonNegativeFinite(x, nameof(x), \"invalid\")")]
    public async Task CodeFix_PreservesExceptionArgumentsAndCompiles_WhenApplied(string condition, string expected)
    {
        using var workspace = new AdhocWorkspace();
        var document = CreateDocument(workspace, $"if ({condition}) throw new ArgumentOutOfRangeException(nameof(x), x, \"invalid\");");
        await VerifyFixAsync(document, expected);
    }

    [Theory]
    [InlineData("if (x < 0) throw new ArgumentOutOfRangeException(nameof(x));", "ThrowIfNegative(x, MathForge.Numerics.Exceptions.MathGuardExceptionKind.OutOfRangeDefault, nameof(x), null)")]
    [InlineData("if (x < 0) throw new ArgumentOutOfRangeException(nameof(x), \"invalid\");", "ThrowIfNegative(x, MathForge.Numerics.Exceptions.MathGuardExceptionKind.OutOfRange, nameof(x), \"invalid\")")]
    [InlineData("if (x < 0 || x > 1) throw new ArgumentException(\"invalid\", nameof(x));", "ThrowIfOutsideBounds(x, 0, 1, MathForge.Numerics.Exceptions.MathGuardExceptionKind.Argument, nameof(x), \"invalid\")")]
    [InlineData("if (x == limit) throw new ArgumentException(\"invalid\");", "ThrowIfEquals(x, limit, MathForge.Numerics.Exceptions.MathGuardExceptionKind.Argument, null, \"invalid\")")]
    [InlineData("if (double.IsNaN(x)) throw new ArgumentOutOfRangeException(nameof(x), \"invalid\");", "ThrowIfIsNaN(x, nameof(x), \"invalid\")")]
    [InlineData("if (x < 0) { throw new ArgumentOutOfRangeException(message: \"bad\", actualValue: x, paramName: nameof(x)); }", "ThrowIfNegative(x, nameof(x), \"bad\")")]
    [InlineData("if (int.IsEvenInteger(n)) throw new ArgumentOutOfRangeException(nameof(n), n, \"bad\");", "ThrowIfEven(n, nameof(n), \"bad\")")]
    [InlineData("if (int.IsOddInteger(n)) throw new ArgumentOutOfRangeException(nameof(n), n, \"bad\");", "ThrowIfOdd(n, nameof(n), \"bad\")")]
    [InlineData("if (!int.IsPow2(n)) throw new ArgumentOutOfRangeException(nameof(n), n, \"bad\");", "ThrowIfNotPowerOfTwo(n, nameof(n), \"bad\")")]
    [InlineData("if (!flag) throw new ArgumentOutOfRangeException(nameof(flag), flag, \"bad\");", "ThrowIfFalse(flag, nameof(flag), \"bad\")")]
    [InlineData("if (flag) throw new ArgumentOutOfRangeException(nameof(flag), flag, \"bad\");", "ThrowIfTrue(flag, nameof(flag), \"bad\")")]
    [InlineData("if (interval.Contains(x)) throw new ArgumentOutOfRangeException(nameof(x), x, \"bad\");", "ThrowIfInRange(x, interval, nameof(x), \"bad\")")]
    [InlineData("if (!interval.Contains(x)) throw new ArgumentOutOfRangeException(nameof(x), x, \"bad\");", "ThrowIfNotInRange(x, interval, nameof(x), \"bad\")")]
    [InlineData("if (v < T.Zero) throw new ArgumentOutOfRangeException(nameof(v), v, \"bad\");", "ThrowIfNegative(v, nameof(v), \"bad\")")]
    [InlineData("if (!T.IsFinite(v) || T.IsZero(v)) throw new ArgumentOutOfRangeException(nameof(v), v, \"bad\");", "ThrowIfNotNonZeroFinite(v, nameof(v), \"bad\")")]
    [InlineData("if (!double.IsFinite(x) || x < 0 || x > 1) throw new ArgumentOutOfRangeException(nameof(x));", "ThrowIfNotProbability(x, nameof(x))")]
    [InlineData("if (!double.IsFinite(x) || x <= 0 || x >= 1) throw new ArgumentOutOfRangeException(nameof(x));", "ThrowIfNotOpenProbability(x, nameof(x))")]
    [InlineData("if (!double.IsFinite(x)) throw new ArithmeticException(\"bad\");", "ThrowIfNotFinite(x, MathForge.Numerics.Exceptions.MathGuardExceptionKind.Arithmetic, null, \"bad\")")]
    [InlineData("if (x == 0) throw new DivideByZeroException();", "ThrowIfZero(x, MathForge.Numerics.Exceptions.MathGuardExceptionKind.DivideByZero, null, null)")]
    [InlineData("if (x > limit) throw new OverflowException(\"bad\");", "ThrowIfGreaterThan(x, limit, MathForge.Numerics.Exceptions.MathGuardExceptionKind.Overflow, null, \"bad\")")]
    [InlineData("if (x < 0) throw new InvalidOperationException(\"bad\");", "ThrowIfNegative(x, MathForge.Numerics.Exceptions.MathGuardExceptionKind.InvalidOperation, null, \"bad\")")]
    [InlineData("if (!Enum.IsDefined(DayOfWeek.Friday)) throw new ArgumentOutOfRangeException(\"day\");", "ThrowIfNotDefined(DayOfWeek.Friday, MathForge.Numerics.Exceptions.MathGuardExceptionKind.OutOfRangeDefault, \"day\", null)")]
    public async Task CodeFix_SelectsMatchingGuard_WhenReplacementExists(string guard, string expected)
    {
        using var workspace = new AdhocWorkspace();
        var document = CreateDocument(workspace, guard);

        await VerifyFixAsync(document, expected);
    }

    [Fact]
    public async Task CodeFix_FindsIfKeyword_WhenStatementIsTopLevel()
    {
        using var workspace = new AdhocWorkspace();

        var project = CreateProject(workspace, true).WithCompilationOptions(new CSharpCompilationOptions(OutputKind.ConsoleApplication));
        var document = project.AddDocument("Program.cs", SourceText.From("""
            using System;
            int count = args.Length;
            if (count < 0)
                throw new ArgumentOutOfRangeException(nameof(count), count, "invalid");
            """));

        await VerifyFixAsync(document, "ThrowIfNegative(count, nameof(count), \"invalid\")");
    }

    private static async Task VerifyFixAsync(Document document, string expected)
    {
        var diagnostic = Assert.Single(await AnalyzeAsync(document));

        Assert.Equal("MFA001", diagnostic.Id);

        var actions = new List<CodeAction>();
        var context = new CodeFixContext(document, diagnostic, (action, _) => actions.Add(action), TestContext.Current.CancellationToken);

        await new MathGuardCodeFixProvider().RegisterCodeFixesAsync(context);

        var operations = await Assert.Single(actions).GetOperationsAsync(TestContext.Current.CancellationToken);
        var solution = Assert.Single(operations.OfType<ApplyChangesOperation>()).ChangedSolution;
        var changed = solution.GetDocument(document.Id)!;
        var text = await changed.GetTextAsync(TestContext.Current.CancellationToken);

        Assert.Contains(expected, text.ToString(), StringComparison.Ordinal);
        Assert.Empty(await AnalyzeAsync(changed));
    }

    [Theory]
    [InlineData("if (x < 0) throw new ArgumentOutOfRangeException(nameof(x), limit, \"invalid\");")]
    [InlineData("if (x < 0) throw new ArgumentOutOfRangeException(nameof(x), x, x.ToString());")]
    [InlineData("if (x < 0) throw new ArgumentException(\"bad\", new Exception());")]
    [InlineData("if (x < 0) throw new ArgumentException(\"bad\") { Source = \"source\" };")]
    [InlineData("if (Math.Abs(x) == 0) throw new ArgumentOutOfRangeException(nameof(x), Math.Abs(x), \"bad\");")]
    [InlineData("if (x < 0 && x > -10) throw new InvalidOperationException(\"bad\");")]
    [InlineData("if (!double.IsFinite(x) || x < 0 || x >= 1) throw new ArgumentOutOfRangeException(nameof(x));")]
    [InlineData("if (!double.IsFinite(x) || x < 0 || limit > 1) throw new ArgumentOutOfRangeException(nameof(x));")]
    [InlineData("if (x < 0) { /* keep */ throw new ArgumentOutOfRangeException(nameof(x), x, \"invalid\"); }")]
    [InlineData("if (x < 0) throw new ArgumentOutOfRangeException(nameof(x), x, \"invalid\"); else return;")]
    public async Task Analyzer_SkipsGuard_WhenReplacementIsUnsafe(string guard)
    {
        using var workspace = new AdhocWorkspace();

        var document = CreateDocument(workspace, guard);

        var diagnostics = await AnalyzeAsync(document);

        Assert.Empty(diagnostics);
    }

    [Theory]
    [InlineData("")]
    [InlineData("namespace MathForge.Numerics.Exceptions { public static class MathGuard { public static void ThrowIfNegative(double x, string name, string message) {} } }")]
    public async Task Analyzer_SkipsDiagnostic_WhenMathForgeHelperIsMissing(string extraSource)
    {
        using var workspace = new AdhocWorkspace();

        var document = CreateDocument(workspace, "if (x < 0) throw new ArgumentOutOfRangeException(nameof(x), x, \"invalid\");", false, extraSource);

        var diagnostics = await AnalyzeAsync(document);

        Assert.Empty(diagnostics);
    }

    private static Document CreateDocument(AdhocWorkspace workspace, string guard, bool includeMath = true, string extraSource = "")
    {
        var project = CreateProject(workspace, includeMath);

        return project.AddDocument("Consumer.cs", SourceText.From($$"""
            using System;
            public class Consumer
            {
                public void Check<T>(double x, double limit, int n, bool flag, T v{{(includeMath ? ", MathForge.Intervals.Interval<double> interval" : "")}}) where T : System.Numerics.INumber<T>
                {
                    {{guard}}
                }
            }
            {{extraSource}}
            """));
    }

    private static Project CreateProject(AdhocWorkspace workspace, bool includeMath)
    {
        var project = workspace.AddProject("Consumer", LanguageNames.CSharp)
            .WithCompilationOptions(new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary))
            .AddMetadataReference(MetadataReference.CreateFromFile(typeof(object).Assembly.Location))
            .AddMetadataReference(MetadataReference.CreateFromFile(Assembly.Load("System.Runtime").Location));

        if (includeMath)
            project = project.AddMetadataReference(MetadataReference.CreateFromFile(typeof(MathGuard).Assembly.Location));

        return project;
    }

    private static async Task<ImmutableArray<Diagnostic>> AnalyzeAsync(Document document)
    {
        var token = TestContext.Current.CancellationToken;
        var compilation = await document.Project.GetCompilationAsync(token);

        Assert.NotNull(compilation);
        Assert.DoesNotContain(compilation.GetDiagnostics(token), d => d.Severity == DiagnosticSeverity.Error);

        return await compilation.WithAnalyzers([new MathGuardAnalyzer()]).GetAnalyzerDiagnosticsAsync(token);
    }
}
