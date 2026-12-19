using MathForge.Analyzers.Matching;
using MathForge.Analyzers.Semantics;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace MathForge.Analyzers;

internal sealed class MathGuardCondition
{
    private readonly MathGuardSemanticFacts _facts;

    public MathGuardCondition(SemanticModel model, CancellationToken token)
    {
        _facts = new MathGuardSemanticFacts(model, token);
    }

    internal MathGuardMatch? Match(ExpressionSyntax condition, ExpressionSyntax? actual)
    {
        if (_facts.GetOperation(condition) is not { } operation)
            return null;

        operation = MathGuardOperationFacts.Unwrap(operation);

        if (actual is null)
            return MatchWithoutActual(operation);

        if (_facts.GetOperation(actual) is not { } value)
            return null;

        value = MathGuardOperationFacts.Unwrap(value);

        if (!_facts.IsStable(value))
            return null;

        if (value.Type?.SpecialType == SpecialType.System_Boolean)
            return MatchBoolean(operation, value);

        return operation switch
        {
            IBinaryOperation
            {
                OperatorKind: BinaryOperatorKind.ConditionalOr,
                OperatorMethod: null
            } binary => MatchFiniteGuard(binary, value),
            IBinaryOperation binary => MatchComparison(binary, value),
            _ => MatchPredicate(operation, value)
        };
    }

    private MathGuardMatch? MatchWithoutActual(IOperation condition)
    {
        return ParsePredicate(condition) switch
        {
            ("IsNaN", var value, false) => CreateMatch(MathGuardKind.ThrowIfIsNaN, value),
            _ => null
        };
    }

    private static MathGuardMatch? MatchBoolean(IOperation condition, IOperation value)
    {
        var operand = MathGuardOperationFacts.UnwrapNegation(condition, out var negated);

        if (!MathGuardOperationFacts.Same(operand, value))
            return null;

        return CreateMatch(negated ? MathGuardKind.ThrowIfFalse : MathGuardKind.ThrowIfTrue, value);
    }

    private MathGuardMatch? MatchPredicate(IOperation condition, IOperation value)
    {
        if (MathGuardOperationFacts.UnwrapNegation(condition, out var negated)
            is not IInvocationOperation invocation)
            return null;

        return MatchInterval(invocation, value, negated)
            ?? MatchNumericPredicate(invocation, value, negated);
    }

    private MathGuardMatch? MatchInterval(IInvocationOperation invocation, IOperation value, bool negated)
    {
        if (invocation is not
            {
                TargetMethod.Name: "Contains",
                Arguments.Length: 1,
                Instance: ILocalReferenceOperation or IParameterReferenceOperation
            })
            return null;

        if (!_facts.IsInterval(invocation.TargetMethod.ContainingType))
            return null;

        if (!MathGuardOperationFacts.Same(invocation.Arguments[0].Value, value))
            return null;

        return CreateMatch(negated ? MathGuardKind.ThrowIfNotInRange : MathGuardKind.ThrowIfInRange, value, invocation.Instance);
    }

    private MathGuardMatch? MatchNumericPredicate(IInvocationOperation invocation, IOperation value, bool negated)
    {
        if (Predicate(invocation) is not { } predicate || !MathGuardOperationFacts.Same(predicate.Value, value)) 
            return null;

        var kind = (predicate.Name, negated) switch
        {
            ("IsFinite", true) => MathGuardKind.ThrowIfNotFinite,
            ("IsInfinity", false) => MathGuardKind.ThrowIfIsInfinity,
            ("IsInteger", true) => MathGuardKind.ThrowIfNotInteger,
            ("IsPow2", true) => MathGuardKind.ThrowIfNotPowerOfTwo,
            ("IsEvenInteger", false) => MathGuardKind.ThrowIfEven,
            ("IsOddInteger", false) => MathGuardKind.ThrowIfOdd,
            _ => MathGuardKind.Unknown
        };

        return CreateMatch(kind, value);
    }

    private MathGuardMatch? MatchFiniteGuard(IBinaryOperation binary, IOperation value)
    {
        if (ParsePredicate(binary.LeftOperand) is not ("IsFinite", var number, true))
            return null;
        
        if (!MathGuardOperationFacts.Same(number, value))
            return null;

        var right = MathGuardOperationFacts.Unwrap(binary.RightOperand);

        if (ParsePredicate(right) is ("IsZero", var argument, false))
        {
            if (MathGuardOperationFacts.Same(argument, value))
            {
                return CreateMatch(MathGuardKind.ThrowIfNotNonZeroFinite, value);
            }
        }

        if (right is not IBinaryOperation check)
            return null;
       
        if (Comparison(check, value) is not { IsZero: true } comparison)
            return null;

        var kind = comparison.Kind switch
        {
            BinaryOperatorKind.LessThan => MathGuardKind.ThrowIfNotNonNegativeFinite,
            BinaryOperatorKind.LessThanOrEqual => MathGuardKind.ThrowIfNotPositiveFinite,
            _ => MathGuardKind.Unknown
        };

        return CreateMatch(kind, value);
    }

    private MathGuardMatch? MatchComparison(IBinaryOperation binary, IOperation value)
    {
        if (Comparison(binary, value) is not { } comparison)
            return null;

        var (kind, bound, zero) = comparison;

        var method = (kind, zero) switch
        {
            (BinaryOperatorKind.LessThan, true) => MathGuardKind.ThrowIfNegative,
            (BinaryOperatorKind.LessThan, false) => MathGuardKind.ThrowIfLessThan,
            (BinaryOperatorKind.LessThanOrEqual, true) => MathGuardKind.ThrowIfNegativeOrZero,
            (BinaryOperatorKind.LessThanOrEqual, false) => MathGuardKind.ThrowIfLessThanOrEqual,
            (BinaryOperatorKind.GreaterThan, true) => MathGuardKind.ThrowIfPositive,
            (BinaryOperatorKind.GreaterThan, false) => MathGuardKind.ThrowIfGreaterThan,
            (BinaryOperatorKind.GreaterThanOrEqual, true) => MathGuardKind.ThrowIfPositiveOrZero,
            (BinaryOperatorKind.GreaterThanOrEqual, false) => MathGuardKind.ThrowIfGreaterThanOrEqual,
            (BinaryOperatorKind.Equals, true) => MathGuardKind.ThrowIfZero,
            (BinaryOperatorKind.Equals, false) => MathGuardKind.ThrowIfEquals,
            (BinaryOperatorKind.NotEquals, true) => MathGuardKind.ThrowIfNotZero,
            (BinaryOperatorKind.NotEquals, false) => MathGuardKind.ThrowIfNotEquals,
            _ => MathGuardKind.Unknown
        };

        return CreateMatch(method, value, zero ? null : bound);
    }

    internal MathGuardMatch? MatchProbability(ExpressionSyntax condition)
    {
        if (_facts.GetOperation(condition) is not { } operation)
            return null;

        var operands = MathGuardOperationFacts.FlattenOr(operation).Take(4).ToArray();

        if (operands.Length != 3)
            return null;

        if (ParsePredicate(operands[0]) is not ("IsFinite", var value, true))
            return null;

        if (operands[1] is not IBinaryOperation lower || operands[2] is not IBinaryOperation upper)
            return null;

        if (Comparison(lower, value) is not { IsZero: true } lowerComparison)
            return null;

        if (Comparison(upper, value) is not { } upperComparison || !_facts.IsOne(upperComparison.Bound))
            return null;

        var kind = (lowerComparison.Kind, upperComparison.Kind) switch
        {
            (BinaryOperatorKind.LessThan, BinaryOperatorKind.GreaterThan) => MathGuardKind.ThrowIfNotProbability,
            (BinaryOperatorKind.LessThanOrEqual, BinaryOperatorKind.GreaterThanOrEqual) => MathGuardKind.ThrowIfNotOpenProbability,
            _ => MathGuardKind.Unknown
        };

        return CreateMatch(kind, value);
    }

    private (string Name, IOperation Value)? Predicate(IInvocationOperation invocation)
    {
        if (invocation is not
            {
                TargetMethod.IsStatic: true,
                Arguments.Length: 1
            })
            return null;

        var method = invocation.TargetMethod;
        var value = MathGuardOperationFacts.Unwrap(invocation.Arguments[0].Value);

        if (method.ReturnType.SpecialType != SpecialType.System_Boolean)
            return null;

        if (!_facts.IsStable(value) || !_facts.SymbolEquals(value.Type, method.Parameters[0].Type))
            return null;

        if (!_facts.SymbolEquals(value.Type, method.ContainingType) && !_facts.IsNumberBase(method.ContainingType))
            return null;

        return (method.Name, value);
    }

    private PredicateMatch? ParsePredicate(IOperation condition)
    {
        if (MathGuardOperationFacts.UnwrapNegation(condition, out var negated) is not IInvocationOperation invocation)
            return null;

        if (Predicate(invocation) is not { } predicate)
            return null;

        return new PredicateMatch(predicate.Name, predicate.Value, negated);
    }

    private ComparisonMatch? Comparison(IBinaryOperation binary, IOperation value)
    {
        if (!MathGuardOperationFacts.IsComparison(binary.OperatorKind) || binary.IsLifted)
            return null;

        var left = MathGuardOperationFacts.Unwrap(binary.LeftOperand);
        var right = MathGuardOperationFacts.Unwrap(binary.RightOperand);

        var reversed = !MathGuardOperationFacts.Same(left, value);

        if (reversed && !MathGuardOperationFacts.Same(right, value))
            return null;

        var bound = reversed ? left : right;
        var zero = _facts.IsZero(bound);

        if (!zero && (!_facts.IsStable(bound) || !_facts.SymbolEquals(value.Type, bound.Type)))
            return null;

        if (reversed && (value.Type is ITypeParameterSymbol || binary.OperatorMethod is not null))
            return null;

        var kind = reversed
            ? MathGuardOperationFacts.ReverseComparison(binary.OperatorKind)
            : binary.OperatorKind;

        return new ComparisonMatch(kind, bound, zero);
    }

    private static MathGuardMatch? CreateMatch(MathGuardKind kind, IOperation value, IOperation? bound = null)
    {
        if (kind == MathGuardKind.Unknown)
            return null;

        if (value.Syntax is not ExpressionSyntax valueSyntax)
            return null;

        if (bound is not null && bound.Syntax is not ExpressionSyntax)
            return null;

        return new MathGuardMatch(kind, valueSyntax, bound?.Syntax as ExpressionSyntax);
    }
}