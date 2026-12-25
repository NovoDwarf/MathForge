using System.Collections.Immutable;
using System.Composition;
using MathForge.Analyzers.Matching;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Formatting;
using Microsoft.CodeAnalysis.Simplification;

namespace MathForge.Analyzers.CodeFixes;

[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(MathGuardCodeFixProvider)), Shared]
public sealed class MathGuardCodeFixProvider : CodeFixProvider
{
    public override ImmutableArray<string> FixableDiagnosticIds => [MathGuardAnalyzer.DiagnosticId];

    public override FixAllProvider GetFixAllProvider() => FixAllProvider.Create(
        (context, document, diagnostics) => FixDocumentAsync(document, diagnostics, context.CancellationToken));

    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        var changed = await FixDocumentAsync(context.Document, context.Diagnostics, context.CancellationToken)
            .ConfigureAwait(false);
        if (changed is null)
            return;

        var action = CodeAction.Create("Use MathGuard", _ => Task.FromResult(changed),
            MathGuardAnalyzer.DiagnosticId);
        context.RegisterCodeFix(action, context.Diagnostics);
    }

    private static async Task<Document?> FixDocumentAsync(Document document, ImmutableArray<Diagnostic> diagnostics,
        CancellationToken cancellationToken)
    {
        var model = await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);
        if (model is null || MathGuardAnalyzer.FindHelper(model.Compilation) is not { } helper)
            return null;

        var root = await model.SyntaxTree.GetRootAsync(cancellationToken).ConfigureAwait(false);
        var replacements = new Dictionary<StatementSyntax, ExpressionStatementSyntax>();
        foreach (var diagnostic in diagnostics)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var span = diagnostic.Location.SourceSpan;
            var keyword = root.FindToken(span.Start);
            if (keyword.Span != span || keyword.Parent is not StatementSyntax statement)
                continue;

            var replacement = statement switch
            {
                IfStatementSyntax conditional when conditional.IfKeyword == keyword =>
                    MathGuardReplacement.TryCreate(conditional, model, helper, cancellationToken),
                ForEachStatementSyntax loop when loop.ForEachKeyword == keyword =>
                    MathGuardForEachReplacement.TryCreate(loop, model, helper, cancellationToken),
                _ => null
            };
            if (replacement is not null)
                replacements[statement] = replacement.WithAdditionalAnnotations(Formatter.Annotation, Simplifier.Annotation);
        }

        if (replacements.Count == 0)
            return null;

        return document.WithSyntaxRoot(root.ReplaceNodes(replacements.Keys, (statement, _) => replacements[statement]));
    }
}
