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

        var matcher = new MathGuardCondition(model, cancellationToken);
        var nullName = expressionSyntax is not null && model.GetConstantValue(expressionSyntax, cancellationToken) is { HasValue: true, Value: null };
        var nullMessage = message is not null && model.GetConstantValue(message, cancellationToken) is { HasValue: true, Value: null };

        // These original overloads preserve the exact exception constructor.
        if (kind == MathExceptionKind.ArgumentOutOfRange && actual is null &&
            message is null && expressionSyntax is not null &&
            matcher.MatchProbability(condition) is { } probability &&
            CallGuard(probability) is { } probabilityCall)
            return probabilityCall;

        if (matcher.Match(condition, actual, expressionSyntax) is { } guard)
        {
            if (actual is not null)
            {
                if (kind == MathExceptionKind.ArgumentOutOfRange && expressionSyntax is not null && message is not null && !nullName && !nullMessage &&
                    guard.Kind is not (MathGuardKind.ThrowIfIsNaN or MathGuardKind.ThrowIfNotProbability or MathGuardKind.ThrowIfNotOpenProbability) &&
                    CallGuard(guard) is { } actualCall)
                    return actualCall;
            }
            else
            {
                if (kind == MathExceptionKind.ArgumentOutOfRange && guard.Kind == MathGuardKind.ThrowIfIsNaN &&
                    expressionSyntax is not null && message is not null && !nullName && !nullMessage && CallGuard(guard) is { } nanCall)
                    return nanCall;

                var exceptionKind = ParseExpression($"global::MathForge.Numerics.Exceptions.MathGuardExceptionKind.{(kind == MathExceptionKind.Argument ? "Argument" : message is null ? "OutOfRangeDefault" : "OutOfRange")}");
                var nullLiteral = LiteralExpression(SyntaxKind.NullLiteralExpression);
                if (Call(guard.Kind.ToString(), guard.Value, guard.Bound, guard.UpperBound,
                         exceptionKind, expressionSyntax ?? nullLiteral, message ?? nullLiteral) is { } specificCall)
                    return specificCall;
            }
        }

        if (actual is not null)
            return null;

        var defaultRangeKind = ParseExpression("global::MathForge.Numerics.Exceptions.MathGuardExceptionKind.OutOfRangeDefault");
        return kind switch
        {
            MathExceptionKind.Argument when message is not null => Call("ThrowIfArgumentInvalid", condition,
                expressionSyntax ?? LiteralExpression(SyntaxKind.NullLiteralExpression), message) ??
                (!nullMessage ? Call("ThrowIfInvalidArgument", condition, message,
                    expressionSyntax ?? LiteralExpression(SyntaxKind.NullLiteralExpression)) : null),
            MathExceptionKind.ArgumentOutOfRange when expressionSyntax is not null && message is null => Call("ThrowIfOutOfRange", condition, defaultRangeKind, expressionSyntax, LiteralExpression(SyntaxKind.NullLiteralExpression)),
            MathExceptionKind.ArgumentOutOfRange when expressionSyntax is not null => Call("ThrowIfOutOfRange", condition, expressionSyntax, message),
            _ => null
        };

        ExpressionStatementSyntax? CallGuard(MathGuardMatch match)
            => Call(match.Kind.ToString(), match.Value, match.Bound, match.UpperBound, expressionSyntax, message);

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

            // String parameters have the same type, so binding alone cannot tell
            // whether a referenced API uses the old or the canonical order.
            var expectedParameters = methodName switch
            {
                "ThrowIfArgumentInvalid" => new[] { "condition", "paramName", "message" },
                "ThrowIfInvalidArgument" => new[] { "condition", "message", "paramName" },
                _ => null
            };
            if (expectedParameters is not null &&
                !method.Parameters.Select(parameter => parameter.Name).SequenceEqual(expectedParameters, StringComparer.Ordinal))
                return null;

            return ExpressionStatement(call).WithTriviaFrom(statement);
        }
    }
}
