using System.Collections.Immutable;
using System.Composition;
using MathForge.Analyzers.Matching;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Editing;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;
using Microsoft.CodeAnalysis.Formatting;
using Microsoft.CodeAnalysis.Simplification;

namespace MathForge.Analyzers.CodeFixes;

/// <summary>Rewrites supported checks as MathGuard calls and corrects misplaced error messages.</summary>
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(MathGuardCodeFixProvider)), Shared]
public sealed class MathGuardCodeFixProvider : CodeFixProvider
{
    /// <summary>Lists the analyzer diagnostics handled by this provider.</summary>
    public override ImmutableArray<string> FixableDiagnosticIds => [MathGuardAnalyzer.DiagnosticId, MathGuardAnalyzer.ArgumentOrderDiagnosticId];

    private const string ExactKey = "MFA001.PreserveException";

    /// <summary>Returns the provider that batches compatible edits within each document.</summary>
    public override FixAllProvider GetFixAllProvider() => FixAllProvider.Create(
        async (context, document, diagnostics) =>
            (await FixDocumentAsync(document, diagnostics, context.CodeActionEquivalenceKey is ExactKey, context.CancellationToken)
                .ConfigureAwait(false)).Document);

    /// <summary>Offers a short guard call and, where applicable, a variant preserving the exception constructor.</summary>
    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        var (changed, hasExact) = await FixDocumentAsync(context.Document, context.Diagnostics, false, context.CancellationToken)
            .ConfigureAwait(false);
        if (changed is null)
            return;

        var id = context.Diagnostics[0].Id;
        var title = id is MathGuardAnalyzer.ArgumentOrderDiagnosticId
            ? "Correct MathGuard argument order"
            : hasExact ? "Use MathGuard with default exception behavior" : "Use MathGuard";
        var action = CodeAction.Create(title, _ => Task.FromResult(changed), id);
        context.RegisterCodeFix(action, context.Diagnostics);
        if (hasExact)
        {
            var exact = CodeAction.Create("Use MathGuard and preserve the original exception", async token =>
                (await FixDocumentAsync(context.Document, context.Diagnostics, true, token).ConfigureAwait(false)).Document!,
                ExactKey);
            context.RegisterCodeFix(exact, context.Diagnostics);
        }
    }

    private static async Task<(Document? Document, bool HasExact)> FixDocumentAsync(Document document, ImmutableArray<Diagnostic> diagnostics,
        bool preserveException, CancellationToken cancellationToken)
    {
        var model = await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);
        if (model is null || MathGuardAnalyzer.FindHelper(model.Compilation) is not { } helper)
            return default;

        var root = await model.SyntaxTree.GetRootAsync(cancellationToken).ConfigureAwait(false);
        var hasExact = false;
        var replacements = new Dictionary<SyntaxNode, SyntaxNode>();
        foreach (var diagnostic in diagnostics)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var span = diagnostic.Location.SourceSpan;
            var keyword = root.FindToken(span.Start);
            if (diagnostic.Id is MathGuardAnalyzer.ArgumentOrderDiagnosticId)
            {
                var invocation = keyword.Parent?.AncestorsAndSelf().OfType<InvocationExpressionSyntax>().FirstOrDefault();
                if (invocation is not null &&
                    MathGuardArgumentOrderReplacement.TryCreate(invocation, model, helper, cancellationToken) is { } argumentFix &&
                    argumentFix.Location.SourceSpan == span)
                    replacements[invocation] = argumentFix.Invocation.WithAdditionalAnnotations(Formatter.Annotation, Simplifier.Annotation);
                continue;
            }

            if (keyword.Parent is SimpleNameSyntax or AliasQualifiedNameSyntax or MemberAccessExpressionSyntax)
            {
                var call = keyword.Parent.AncestorsAndSelf().OfType<InvocationExpressionSyntax>()
                    .FirstOrDefault(candidate => candidate.Expression.Span == span);
                if (call is not null && StandardArgumentGuard.TryCreate(call, model, helper, cancellationToken) is { } guard)
                    replacements[call] = Annotate(guard);
                continue;
            }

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
            if (replacement is null)
                continue;

            if (!preserveException && TryShorten(replacement, model, helper, statement.SpanStart) is { } shorter)
            {
                replacement = shorter;
                hasExact = true;
            }
            replacements[statement] = Annotate(replacement);
        }

        if (replacements.Count == 0)
            return default;

        var changed = document.WithSyntaxRoot(root.ReplaceNodes(replacements.Keys, (statement, _) => replacements[statement]));
        changed = await ImportAdder.AddImportsAsync(changed, Simplifier.AddImportsAnnotation, cancellationToken: cancellationToken)
            .ConfigureAwait(false);
        return (changed, hasExact);
    }

    private static SyntaxNode Annotate(SyntaxNode replacement)
        => replacement.WithAdditionalAnnotations(Formatter.Annotation, Simplifier.Annotation, Simplifier.AddImportsAnnotation);

    private static ExpressionStatementSyntax? TryShorten(ExpressionStatementSyntax statement, SemanticModel model,
        INamedTypeSymbol helper, int position)
    {
        var call = (InvocationExpressionSyntax)statement.Expression;
        var arguments = call.ArgumentList.Arguments;
        if (arguments.Count < 4 ||
            model.GetSpeculativeSymbolInfo(position, call, SpeculativeBindingOption.BindAsExpression).Symbol is not IMethodSymbol original ||
            original.Parameters[arguments.Count - 3].Type.Name is not "MathGuardExceptionKind")
            return null;

        var inputs = arguments.Take(arguments.Count - 3).ToList();
        var parameter = arguments[arguments.Count - 2];
        var message = arguments[arguments.Count - 1];
        var includeName = !parameter.Expression.IsKind(SyntaxKind.NullLiteralExpression) &&
            !(parameter.Expression is InvocationExpressionSyntax { Expression: IdentifierNameSyntax { Identifier.ValueText: "nameof" } } name &&
              name.ArgumentList.Arguments.Count == 1 && inputs[0].Expression is IdentifierNameSyntax identifier &&
              name.ArgumentList.Arguments[0].Expression.IsEquivalentTo(identifier));
        if (includeName)
            inputs.Add(parameter);
        if (!message.Expression.IsKind(SyntaxKind.NullLiteralExpression))
            inputs.Add(includeName ? message : message.WithNameColon(NameColon(IdentifierName("message"))));

        var shorter = call.WithArgumentList(ArgumentList(SeparatedList(inputs)));
        if (model.GetSpeculativeSymbolInfo(position, shorter, SpeculativeBindingOption.BindAsExpression).Symbol
            is not IMethodSymbol method || !SymbolEqualityComparer.Default.Equals(method.ContainingType, helper))
            return null;

        return statement.WithExpression(shorter);
    }
}
