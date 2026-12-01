using System.Collections.Immutable;
using MathForge.Analyzers;
using MathForge.Numerics.Exceptions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace MathForge.Tests.Analyzers;

public sealed class MathArgumentExceptionAnalyzerTests
{
    private static readonly ImmutableArray<MetadataReference> References =
        ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator)
        .Append(typeof(MathArgumentException).Assembly.Location)
        .Distinct()
        .Select(path => MetadataReference.CreateFromFile(path))
        .ToImmutableArray<MetadataReference>();

    [Theory]
    [InlineData("double.IsNaN(value)", "nameof(value), \"Bad\"", "ThrowIfIsNaN")]
    [InlineData("!double.IsFinite(value)", "nameof(value), value, \"Bad\"", "ThrowIfNotFinite")]
    [InlineData("double.IsInfinity(value)", "nameof(value), value, \"Bad\"", "ThrowIfIsInfinity")]
    [InlineData("value < 0", "nameof(value), value, \"Bad\"", "ThrowIfNegative")]
    [InlineData("value <= 0", "nameof(value), value, \"Bad\"", "ThrowIfNegativeOrZero")]
    [InlineData("value > 0", "nameof(value), value, \"Bad\"", "ThrowIfPositive")]
    [InlineData("value >= 0", "nameof(value), value, \"Bad\"", "ThrowIfPositiveOrZero")]
    [InlineData("value == 0", "nameof(value), value, \"Bad\"", "ThrowIfZero")]
    [InlineData("value < bound", "nameof(value), value, \"Bad\"", "ThrowIfLessThan")]
    [InlineData("value <= bound", "nameof(value), value, \"Bad\"", "ThrowIfLessThanOrEqual")]
    [InlineData("value > bound", "nameof(value), value, \"Bad\"", "ThrowIfGreaterThan")]
    [InlineData("value >= bound", "nameof(value), value, \"Bad\"", "ThrowIfGreaterThanOrEqual")]
    public async Task Fix_ReplacesGuardAndProducesCompilableCode(string condition, string arguments, string helper)
    {
        using var workspace = new AdhocWorkspace();
        var document = CreateDocument(workspace, $"if ({condition}) {{ throw new System.ArgumentOutOfRangeException({arguments}); }}");
        var diagnostics = await AnalyzeAsync(document);
        var diagnostic = Assert.Single(diagnostics);
        Assert.Equal("MFA001", diagnostic.Id);
        var actions = new List<CodeAction>();
        await new MathArgumentExceptionCodeFixProvider().RegisterCodeFixesAsync(
            new CodeFixContext(document, diagnostic, (action, _) => actions.Add(action), default));
        var operations = await Assert.Single(actions).GetOperationsAsync(default);
        var change = Assert.Single(operations.OfType<ApplyChangesOperation>());
        var fixedDocument = change.ChangedSolution.GetDocument(document.Id)!;
        var text = (await fixedDocument.GetTextAsync()).ToString();
        Assert.Contains(helper + "(", text);
        Assert.DoesNotContain("throw new", text);
        Assert.Contains("nameof(value)", text);
        Assert.Contains("\"Bad\"", text);
        Assert.Empty((await fixedDocument.Project.GetCompilationAsync())!.GetDiagnostics()
            .Where(item => item.Severity == DiagnosticSeverity.Error));
        Assert.Empty(await AnalyzeAsync(fixedDocument));
    }

    [Theory]
    [InlineData("if (value < 0) throw new System.ArgumentOutOfRangeException(nameof(value));")]
    [InlineData("if (value < 0) throw new System.ArgumentException(\"Bad\");")]
    [InlineData("if (value < 0) { value++; throw new System.ArgumentOutOfRangeException(nameof(value), value, \"Bad\"); }")]
    [InlineData("if (value < 0) throw new System.ArgumentOutOfRangeException(nameof(value), value, \"Bad\"); else value++;")]
    [InlineData("if (value < 0) throw new System.ArgumentOutOfRangeException(nameof(value), bound, \"Bad\");")]
    [InlineData("if (value != 0) throw new System.ArgumentOutOfRangeException(nameof(value), value, \"Bad\");")]
    [InlineData("if (GetValue() < 0) throw new System.ArgumentOutOfRangeException(nameof(value), GetValue(), \"Bad\");")]
    [InlineData("if (value < 0) throw new System.ArgumentOutOfRangeException(nameof(value), value, GetMessage());")]
    public async Task UnsupportedGuards_AreNotReported(string body)
    {
        using var workspace = new AdhocWorkspace();
        var document = CreateDocument(workspace, body);

        var diagnostics = await AnalyzeAsync(document);

        Assert.Empty(diagnostics);
    }

    [Fact]
    public async Task MissingHelper_IsNotReported()
    {
        using var workspace = new AdhocWorkspace();
        var document = CreateDocument(workspace, "if (value < 0) throw new System.ArgumentOutOfRangeException(nameof(value), value, \"Bad\");");
        var project = document.Project.RemoveMetadataReference(
            document.Project.MetadataReferences.Single(reference => reference.Display == typeof(MathArgumentException).Assembly.Location));
        var diagnostics = await AnalyzeAsync(project.GetDocument(document.Id)!);

        Assert.Empty(diagnostics);
    }

    private static Document CreateDocument(AdhocWorkspace workspace, string body)
    {
        var project = workspace.AddProject("Test", LanguageNames.CSharp)
            .WithCompilationOptions(new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary))
            .WithMetadataReferences(References);
        return project.AddDocument("Test.cs", $$"""
            class Example
            {
                static double GetValue() => 0;
                static string GetMessage() => "Bad";
                void Validate(double value, double bound)
                {
                    {{body}}
                }
            }
            """);
    }

    private static async Task<ImmutableArray<Diagnostic>> AnalyzeAsync(Document document)
    {
        var compilation = (await document.Project.GetCompilationAsync())!;
        return await compilation.WithAnalyzers([new MathArgumentExceptionAnalyzer()]).GetAnalyzerDiagnosticsAsync();
    }
}
