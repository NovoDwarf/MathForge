using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

namespace MathForge.Analyzers.Matching;

internal static class MathGuardForEachReplacement
{
    internal static ExpressionStatementSyntax? TryCreate(ForEachStatementSyntax statement, SemanticModel model,
        INamedTypeSymbol helperType, CancellationToken token)
    {
        if (statement.ContainsDiagnostics || statement.ContainsDirectives ||
            statement.AwaitKeyword.RawKind != 0 ||
            statement.DescendantTrivia().Any(trivia => statement.Span.Contains(trivia.Span) &&
                trivia.Kind() is SyntaxKind.SingleLineCommentTrivia or SyntaxKind.MultiLineCommentTrivia))
            return null;

        var body = statement.Statement is BlockSyntax { Statements.Count: 1 } block
            ? block.Statements[0] : statement.Statement;
        if (body is not IfStatementSyntax conditional ||
            model.GetDeclaredSymbol(statement, token) is not ILocalSymbol { RefKind: RefKind.None } variable ||
            model.GetTypeInfo(statement.Expression, token).Type is not INamedTypeSymbol { TypeArguments.Length: 1 } collection)
            return null;

        // Only built-in span enumeration has the same non-null, one-pass semantics
        // as the guard. Do not silently change a custom enumerator or null array.
        var span = model.Compilation.GetTypeByMetadataName("System.Span`1");
        var readOnlySpan = model.Compilation.GetTypeByMetadataName("System.ReadOnlySpan`1");
        var symbols = SymbolEqualityComparer.Default;
        if (!symbols.Equals(collection.OriginalDefinition, span) &&
            !symbols.Equals(collection.OriginalDefinition, readOnlySpan))
            return null;

        var enumeration = model.GetForEachStatementInfo(statement);
        if (!enumeration.ElementConversion.IsIdentity || !symbols.Equals(variable.Type, collection.TypeArguments[0]))
            return null;

        if (new MathExceptionMatcher(model, helperType, token).Match(conditional) is not
            var (kind, condition, paramName, actual, message))
            return null;

        var guard = new MathGuardCondition(model, token).Match(condition, actual, paramName);
        if (guard is not { } match || !symbols.Equals(model.GetSymbolInfo(match.Value, token).Symbol, variable))
            return null;

        var method = match.Kind switch
        {
            MathGuardKind.ThrowIfNotFinite => "ThrowIfAnyNotFinite",
            MathGuardKind.ThrowIfNotPositiveFinite => "ThrowIfAnyNotPositiveFinite",
            MathGuardKind.ThrowIfNotNonNegativeFinite => "ThrowIfAnyNotNonNegativeFinite",
            _ => null
        };
        if (method is null)
            return null;

        var nullLiteral = LiteralExpression(SyntaxKind.NullLiteralExpression);
        var arguments = new List<ExpressionSyntax> { statement.Expression };
        if (actual is null)
        {
            var exceptionKind = kind == MathExceptionKind.Argument ? "Argument" :
                message is null ? "OutOfRangeDefault" : "OutOfRange";
            arguments.Add(ParseExpression($"global::MathForge.Numerics.Exceptions.MathGuardExceptionKind.{exceptionKind}"));
        }
        else
        {
            if (kind != MathExceptionKind.ArgumentOutOfRange || message is null ||
                !symbols.Equals(model.GetSymbolInfo(actual, token).Symbol, variable))
                return null;
        }
        arguments.Add(OutsideLoop(paramName));
        arguments.Add(OutsideLoop(message));

        // Explicit type argument supports Span<T> -> ReadOnlySpan<T> even on
        // language versions where this conversion does not participate in inference.
        var elementType = variable.Type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
        var target = ParseExpression($"global::{MathGuardAnalyzer.HelperTypeName}.{method}<{elementType}>");
        var invocation = InvocationExpression(target,
            ArgumentList(SeparatedList(arguments.Select(expression => Argument(expression.WithoutTrivia())))));
        if (model.GetSpeculativeSymbolInfo(statement.SpanStart, invocation, SpeculativeBindingOption.BindAsExpression).Symbol
            is not IMethodSymbol invoked || !symbols.Equals(invoked.ContainingType, helperType))
            return null;

        return ExpressionStatement(invocation).WithTriviaFrom(statement);

        ExpressionSyntax OutsideLoop(ExpressionSyntax? expression)
        {
            if (expression is null)
                return nullLiteral;

            // nameof(loopVariable) and local const expressions must not escape scope.
            if (expression.DescendantNodesAndSelf().OfType<IdentifierNameSyntax>()
                .Any(identifier => symbols.Equals(model.GetSymbolInfo(identifier, token).Symbol, variable)))
                return model.GetConstantValue(expression, token) is { HasValue: true, Value: string text }
                    ? LiteralExpression(SyntaxKind.StringLiteralExpression, Literal(text)) : nullLiteral;
            return expression;
        }
    }

    internal static ForEachStatementSyntax? DirectLoop(IfStatementSyntax statement)
        => statement.Parent switch
        {
            ForEachStatementSyntax direct when direct.Statement == statement => direct,
            BlockSyntax { Statements.Count: 1, Parent: ForEachStatementSyntax loop } => loop,
            _ => null
        };
}
