using MathForge.Analyzers.Semantics;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace MathForge.Analyzers.Matching;

internal sealed class MathExceptionMatcher
{
    private readonly SemanticModel _model;
    private readonly CancellationToken _token;
    private readonly INamedTypeSymbol _helperType;

    private readonly INamedTypeSymbol? _argumentException;
    private readonly INamedTypeSymbol? _outOfRangeException;

    public MathExceptionMatcher(
        SemanticModel model,
        INamedTypeSymbol helperType,
        CancellationToken token)
    {
        _model = model;
        _helperType = helperType;
        _token = token;

        _argumentException = model.Compilation.GetTypeByMetadataName("System.ArgumentException");
        _outOfRangeException = model.Compilation.GetTypeByMetadataName("System.ArgumentOutOfRangeException");
    }

    public MathExceptionMatch? Match(IfStatementSyntax statement)
    {
        if (!IsSupportedStatement(statement))
            return null;

        if (_model.GetOperation(statement, _token) is not IConditionalOperation conditional)
            return null;

        if (conditional.WhenFalse is not null)
            return null;

        var condition =  MathGuardOperationFacts.Unwrap(conditional.Condition);

        if (!IsSupportedCondition(condition))
            return null;

        if (GetExceptionCreation(conditional.WhenTrue) is not { } creation)
            return null;

        if (GetExceptionKind(creation.Type) is not { } kind)
            return null;

        if (!HasSupportedArguments(creation, kind))
            return null;

        if (kind == MathExceptionKind.Argument && creation.Arguments.Any(argument => argument.Parameter?.Name is not ("message" or "paramName")))
            return null;

        if (condition.Syntax is not ExpressionSyntax expression)
            return null;

        return new MathExceptionMatch(
            kind,
            expression,
            ArgumentFor(creation, "paramName"),
            ArgumentFor(creation, "actualValue"),
            ArgumentFor(creation, "message"));
    }

    private bool IsSupportedStatement(IfStatementSyntax statement)
    {
        if (statement.ContainsDiagnostics || statement.ContainsDirectives)
            return false;

        if (statement.DescendantTrivia().Any(trivia => statement.Span.Contains(trivia.Span) && trivia.Kind() is SyntaxKind.SingleLineCommentTrivia or SyntaxKind.MultiLineCommentTrivia))
            return false;

        var enclosing = _model.GetEnclosingSymbol(statement.SpanStart, _token);

        return !SymbolEqualityComparer.Default.Equals(enclosing?.ContainingType, _helperType);
    }

    private static IObjectCreationOperation? GetExceptionCreation(IOperation operation)
    {
        if (operation is IBlockOperation block)
        {
            if (block.Operations.Length != 1)
                return null;

            operation = block.Operations[0];
        }

        if (operation is not IThrowOperation { Exception: { } exception })
            return null;

        exception =  MathGuardOperationFacts.Unwrap(exception);

        // Throw may implicitly convert a derived exception
        // to System.Exception.
        while (exception is IConversionOperation
               {
                   IsImplicit: true,
                   Conversion.IsReference: true,
                   OperatorMethod: null
               } conversion)
        {
            exception = MathGuardOperationFacts.Unwrap(conversion.Operand);
        }

        return exception is IObjectCreationOperation
        {
            Initializer: null,
            Syntax: ObjectCreationExpressionSyntax
        } creation
            ? creation
            : null;
    }

    private static bool IsSupportedCondition(IOperation condition)
    {
        if (condition.Type?.SpecialType != SpecialType.System_Boolean)
            return false;
        
        return !condition.Syntax.DescendantNodesAndSelf().Any(node => node is VariableDesignationSyntax);
    }

    private static bool HasSupportedArguments(IObjectCreationOperation creation, MathExceptionKind kind)
    {
        if (kind is not (MathExceptionKind.Argument or MathExceptionKind.ArgumentOutOfRange))
            return creation.Arguments.Length == 0 || creation.Arguments.Length == 1 &&
                creation.Arguments[0].Parameter?.Name == "message" &&
                creation.Arguments[0].Value.ConstantValue is { HasValue: true, Value: string };

        if (creation.Arguments.Length is < 1 or > 3)
            return false;
       
        return creation.Arguments.All(IsSupportedArgument);
    }

    private static bool IsSupportedArgument(IArgumentOperation argument)
    {
        if (argument is not { IsImplicit: false, Syntax: ArgumentSyntax })
            return false;

        if (argument.Parameter?.Name == "actualValue")
            return true;
        
        return argument.Value.ConstantValue is { HasValue: true, Value: string or null } && argument.Parameter?.Type.SpecialType == SpecialType.System_String;
    }

    private MathExceptionKind? GetExceptionKind(ITypeSymbol? type)
    {
        if (type is null)
            return null;

        if (SymbolEqualityComparer.Default.Equals(type, _argumentException))
            return MathExceptionKind.Argument;

        if (SymbolEqualityComparer.Default.Equals(type, _outOfRangeException))
            return MathExceptionKind.ArgumentOutOfRange;

        foreach (var (name, kind) in new[]
        {
            ("System.ArithmeticException", MathExceptionKind.Arithmetic),
            ("System.OverflowException", MathExceptionKind.Overflow),
            ("System.InvalidOperationException", MathExceptionKind.InvalidOperation),
            ("System.DivideByZeroException", MathExceptionKind.DivideByZero)
        })
            if (SymbolEqualityComparer.Default.Equals(type, _model.Compilation.GetTypeByMetadataName(name)))
                return kind;

        return null;
    }

    private static ExpressionSyntax? ArgumentFor(IObjectCreationOperation creation, string name)
    {
        return creation.Arguments
            .FirstOrDefault(argument => argument.Parameter?.Name == name)
            ?.Syntax is ArgumentSyntax syntax
                ? syntax.Expression
                : null;
    }
}