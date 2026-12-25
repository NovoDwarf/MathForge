using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

namespace MathForge.Analyzers.Matching;

internal static class MathGuardArgumentOrderReplacement
{
    internal static (InvocationExpressionSyntax Invocation, Location Location)? TryCreate(
        InvocationExpressionSyntax invocation, SemanticModel model, INamedTypeSymbol helper, CancellationToken token)
    {
        if (invocation.ContainsDiagnostics || invocation.ContainsDirectives ||
            !invocation.ArgumentList.Arguments.Any(argument => argument.NameColon is null &&
                argument.Expression is LiteralExpressionSyntax literal && LooksLikeMessage(literal.Token.ValueText)) ||
            model.GetOperation(invocation, token) is not IInvocationOperation operation ||
            !SymbolEqualityComparer.Default.Equals(operation.TargetMethod.ContainingType, helper))
            return null;

        var name = operation.Arguments.FirstOrDefault(argument => argument.Parameter?.Name == "paramName");
        var message = operation.Arguments.FirstOrDefault(argument => argument.Parameter?.Name == "message");
        if (name is not { IsImplicit: false, Syntax: ArgumentSyntax { NameColon: null } nameSyntax } ||
            nameSyntax.Expression is not LiteralExpressionSyntax ||
            name.Value.ConstantValue is not { HasValue: true, Value: string text } ||
            !LooksLikeMessage(text) || message is null)
            return null;

        InvocationExpressionSyntax replacement;
        if (message.IsImplicit)
        {
            if (!name.Parameter!.IsOptional)
                return null;
            replacement = invocation.ReplaceNode(nameSyntax,
                nameSyntax.WithNameColon(NameColon(IdentifierName("message"))));
        }
        else
        {
            if (message.Syntax is not ArgumentSyntax { NameColon: null } messageSyntax ||
                message.Value is not INameOfOperation)
                return null;

            // Both arguments are compile-time strings, so swapping them cannot
            // reorder observable computations.
            replacement = invocation.ReplaceNodes(new[] { nameSyntax, messageSyntax }, (original, _) =>
                original == nameSyntax
                    ? nameSyntax.WithExpression(messageSyntax.Expression.WithTriviaFrom(nameSyntax.Expression))
                    : messageSyntax.WithExpression(nameSyntax.Expression.WithTriviaFrom(messageSyntax.Expression)));
        }

        if (model.GetSpeculativeSymbolInfo(invocation.SpanStart, replacement, SpeculativeBindingOption.BindAsExpression).Symbol
            is not IMethodSymbol target || !SymbolEqualityComparer.Default.Equals(target, operation.TargetMethod))
            return null;

        return (replacement, nameSyntax.Expression.GetLocation());
    }

    private static bool LooksLikeMessage(string value)
        => value.Any(char.IsWhiteSpace) && value.Length > 0 && value[value.Length - 1] is '.' or '!' or '?';
}
