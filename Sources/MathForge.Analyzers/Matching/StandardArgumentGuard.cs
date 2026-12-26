using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

namespace MathForge.Analyzers.Matching;

internal static class StandardArgumentGuard
{
    internal static InvocationExpressionSyntax? TryCreate(InvocationExpressionSyntax invocation, SemanticModel model,
        INamedTypeSymbol helper, CancellationToken token)
    {
        var name = invocation.Expression switch
        {
            MemberAccessExpressionSyntax member => member.Name,
            SimpleNameSyntax simple => simple,
            _ => null
        };
        if (name is null || !name.Identifier.ValueText.StartsWith("ThrowIf", StringComparison.Ordinal) ||
            invocation.ContainsDiagnostics || invocation.ContainsDirectives ||
            invocation.Expression.DescendantTrivia().Any(t => invocation.Expression.Span.Contains(t.Span) &&
                t.Kind() is SyntaxKind.SingleLineCommentTrivia or SyntaxKind.MultiLineCommentTrivia) ||
            model.GetSymbolInfo(invocation, token).Symbol is not IMethodSymbol { IsStatic: true } source ||
            SymbolEqualityComparer.Default.Equals(model.GetEnclosingSymbol(invocation.SpanStart, token)?.ContainingType, helper))
            return null;

        if (!IsSupported(source, model.Compilation))
            return null;

        var method = source.Name switch
        {
            "ThrowIfEqual" => "ThrowIfEquals",
            "ThrowIfNotEqual" => "ThrowIfNotEquals",
            _ => source.Name
        };
        var target = MemberAccessExpression(SyntaxKind.SimpleMemberAccessExpression,
            ParseExpression($"global::{MathGuardAnalyzer.HelperTypeName}"),
            name.WithIdentifier(Identifier(method)).WithoutTrivia());
        var arguments = invocation.ArgumentList.Arguments;
        var overload = helper.GetMembers(method).OfType<IMethodSymbol>()
            .FirstOrDefault(candidate => candidate.Parameters.Length == source.Parameters.Length + 1 &&
                candidate.Parameters[candidate.Parameters.Length - 1].IsOptional);
        if (overload is null)
            return null;

        for (var i = 0; i < arguments.Count; i++)
        {
            var argument = arguments[i];
            if (argument.NameColon is not { } colon)
                continue;

            var parameter = source.Parameters.First(p => string.Equals(p.Name, colon.Name.Identifier.ValueText, StringComparison.Ordinal));
            var newName = overload.Parameters[parameter.Ordinal].Name;
            arguments = arguments.Replace(argument, argument.WithNameColon(
                colon.WithName(IdentifierName(newName).WithTriviaFrom(colon.Name))));
        }

        var last = arguments.Last();
        if (arguments.Count == source.Parameters.Length && last.Expression.IsKind(SyntaxKind.NullLiteralExpression) &&
            (last.NameColon is null || last.NameColon.Name.Identifier.ValueText is "paramName") && !last.ContainsDirectives &&
            !last.DescendantTrivia().Any(t => t.IsKind(SyntaxKind.SingleLineCommentTrivia) || t.IsKind(SyntaxKind.MultiLineCommentTrivia)))
            arguments = arguments.RemoveAt(arguments.Count - 1);

        var call = invocation.WithExpression(target).WithArgumentList(invocation.ArgumentList.WithArguments(arguments));
        if (model.GetSpeculativeSymbolInfo(invocation.SpanStart, call, SpeculativeBindingOption.BindAsExpression).Symbol
            is not IMethodSymbol bound || !SymbolEqualityComparer.Default.Equals(bound.OriginalDefinition, overload) ||
            !Enumerable.SequenceEqual(bound.TypeArguments, source.TypeArguments, SymbolEqualityComparer.Default))
            return null;

        return call.WithTriviaFrom(invocation);
    }

    private static bool IsSupported(IMethodSymbol source, Compilation compilation)
    {
        var typeName = source.Name switch
        {
            "ThrowIfNull" => "System.ArgumentNullException",
            "ThrowIfNullOrEmpty" or "ThrowIfNullOrWhiteSpace" => "System.ArgumentException",
            "ThrowIfNegative" or "ThrowIfNegativeOrZero" or "ThrowIfZero" or
            "ThrowIfEqual" or "ThrowIfNotEqual" or "ThrowIfLessThan" or "ThrowIfLessThanOrEqual" or
            "ThrowIfGreaterThan" or "ThrowIfGreaterThanOrEqual" => "System.ArgumentOutOfRangeException",
            _ => null
        };
        if (typeName is null || !SymbolEqualityComparer.Default.Equals(source.ContainingType,
                compilation.GetSpecialType(SpecialType.System_Object).ContainingAssembly.GetTypeByMetadataName(typeName)))
            return false;

        // BCL ordering and equality use CompareTo/Equals, which differ from operators on NaN.
        if (source.IsGenericMethod && source.Name is not "ThrowIfZero" &&
            source.TypeArguments[0].SpecialType is not (>= SpecialType.System_SByte and <= SpecialType.System_Decimal
                or SpecialType.System_IntPtr or SpecialType.System_UIntPtr))
            return false;

        return true;
    }
}
