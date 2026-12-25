using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace MathForge.Analyzers.Semantics;

public static class MathGuardOperationFacts
{
    public static IOperation Unwrap(IOperation operation)
    {
        while (operation is IParenthesizedOperation parenthesized)
            operation = parenthesized.Operand;

        return operation;
    }

    // C# promotes small integral operands to Int32 without changing their values.
    public static IOperation UnwrapComparisonOperand(IOperation operation)
    {
        operation = Unwrap(operation);
        if (operation is IConversionOperation
            {
                IsImplicit: true,
                OperatorMethod: null,
                Type.SpecialType: SpecialType.System_Int32
            } conversion &&
            conversion.Operand.Type?.SpecialType is SpecialType.System_Byte or SpecialType.System_SByte
                or SpecialType.System_Int16 or SpecialType.System_UInt16)
            return Unwrap(conversion.Operand);

        return operation;
    }

    public static IOperation UnwrapNegation(
        IOperation operation,
        out bool negated)
    {
        operation = Unwrap(operation);

        if (operation is IUnaryOperation
            {
                OperatorKind: UnaryOperatorKind.Not,
                OperatorMethod: null
            } unary)
        {
            negated = true;
            return Unwrap(unary.Operand);
        }

        negated = false;
        return operation;
    }

    public static bool Same(IOperation left, IOperation right)
    {
        left = Unwrap(left);
        right = Unwrap(right);

        if (!SymbolEqualityComparer.Default.Equals(left.Type, right.Type))
            return false;

        return (left, right) switch
        {
            (ILocalReferenceOperation a, ILocalReferenceOperation b)
                => SymbolEqualityComparer.Default.Equals(a.Local, b.Local),

            (IParameterReferenceOperation a, IParameterReferenceOperation b)
                => SymbolEqualityComparer.Default.Equals(a.Parameter, b.Parameter),

            _ when left.ConstantValue.HasValue &&
                   right.ConstantValue.HasValue
                => Equals(
                    left.ConstantValue.Value,
                    right.ConstantValue.Value),

            _ => false
        };
    }

    public static BinaryOperatorKind ReverseComparison(
        BinaryOperatorKind kind)
    {
        return kind switch
        {
            BinaryOperatorKind.LessThan
                => BinaryOperatorKind.GreaterThan,

            BinaryOperatorKind.LessThanOrEqual
                => BinaryOperatorKind.GreaterThanOrEqual,

            BinaryOperatorKind.GreaterThan
                => BinaryOperatorKind.LessThan,

            BinaryOperatorKind.GreaterThanOrEqual
                => BinaryOperatorKind.LessThanOrEqual,

            _ => kind
        };
    }

    public static bool IsComparison(BinaryOperatorKind kind)
    {
        return kind is
            BinaryOperatorKind.LessThan or
            BinaryOperatorKind.LessThanOrEqual or
            BinaryOperatorKind.GreaterThan or
            BinaryOperatorKind.GreaterThanOrEqual or
            BinaryOperatorKind.Equals or
            BinaryOperatorKind.NotEquals;
    }

    public static IEnumerable<IOperation> FlattenOr(
        IOperation operation)
    {
        operation = Unwrap(operation);

        if (operation is IBinaryOperation
            {
                OperatorKind: BinaryOperatorKind.ConditionalOr,
                OperatorMethod: null
            } binary)
        {
            foreach (var operand in FlattenOr(binary.LeftOperand))
                yield return operand;

            foreach (var operand in FlattenOr(binary.RightOperand))
                yield return operand;

            yield break;
        }

        yield return operation;
    }
}