using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

namespace MathForge.Analyzers.Matching;

internal static class MathGuardReplacement
{
    public static ExpressionStatementSyntax? TryCreate(IfStatementSyntax statement, SemanticModel model, INamedTypeSymbol helperType, CancellationToken cancellationToken)
    {
        var exceptionMatcher = new MathExceptionMatcher(
            model, helperType, cancellationToken);

        if (exceptionMatcher.Match(statement) is not var (kind, condition, expressionSyntax, actual, message))
            return null;

        if (kind == MathExceptionKind.Argument)
        {
            return message is null
                ? null
                : Call("ThrowIfInvalidArgument", condition, message, expressionSyntax);
        }

        if (kind != MathExceptionKind.ArgumentOutOfRange || expressionSyntax is null)
            return null;

        var matcher = new MathGuardCondition(model, cancellationToken);

        if (message is null && actual is null && matcher.MatchProbability(condition) is { } probability)
            return CallGuard(probability);

        if (message is not null && matcher.Match(condition, actual) is { } guard)
            return CallGuard(guard);

        return actual is null
            ? Call("ThrowIfOutOfRange", condition, expressionSyntax, message)
            : null;

        ExpressionStatementSyntax? CallGuard(MathGuardMatch match)
            => Call(match.Kind.ToString(), match.Value, match.Bound, expressionSyntax, message);

        ExpressionStatementSyntax? Call(string methodName, params ExpressionSyntax?[] expressions)
        {
            var arguments = expressions
                .OfType<ExpressionSyntax>()
                .Select(expression => Argument(expression.WithoutTrivia()));

            var target = ParseExpression(
                $"global::{MathGuardAnalyzer.HelperTypeName}.{methodName}");

            var call = InvocationExpression(
                target,
                ArgumentList(SeparatedList(arguments)));

            var symbol = model.GetSpeculativeSymbolInfo(
                statement.SpanStart,
                call,
                SpeculativeBindingOption.BindAsExpression);

            if (symbol.Symbol is not IMethodSymbol method ||
                !SymbolEqualityComparer.Default.Equals(
                    method.ContainingType, helperType))
                return null;

            return ExpressionStatement(call).WithTriviaFrom(statement);
        }
    }
}
