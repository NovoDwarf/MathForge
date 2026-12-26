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

    internal MathGuardMatch? Match(ExpressionSyntax condition, ExpressionSyntax? actual, ExpressionSyntax? parameterName = null)
    {
        if (_facts.GetOperation(condition) is not { } operation)
            return null;

        operation = MathGuardOperationFacts.Unwrap(operation);

        if (actual is null)
        {
            if (MatchSpanShape(operation) is { } shape)
                return shape;
           
            if (MatchProbability(condition) is { } probability)
                return probability;

            // Prefer a named operand when both sides are possible; otherwise retain source order.
            var name = parameterName is null ? null : _facts.GetOperation(parameterName)?.ConstantValue.Value as string;
            var candidates = operation.DescendantsAndSelf()
                .Where(candidate => candidate is ILocalReferenceOperation or IParameterReferenceOperation)
                .Where(candidate => _facts.IsStable(candidate))
                .OrderByDescending(candidate => candidate.Syntax.ToString() == name);
           
            foreach (var candidate in candidates)
                if (candidate.Syntax is ExpressionSyntax syntax && Match(condition, syntax) is { } match)
                    return match;
          
            return MatchEnumDefinition(operation) ?? MatchWithoutActual(operation) ?? MatchDirectComparison(operation) ?? MatchDirectPredicate(operation);
        }

        if (_facts.GetOperation(actual) is not { } value)
            return null;

        value = MathGuardOperationFacts.Unwrap(value);

        if (!_facts.IsStable(value))
            return null;

        if (value.Type?.SpecialType == SpecialType.System_Boolean)
            return MatchBoolean(operation, value);

        return MatchBounds(operation, value) ?? operation switch
        {
            IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalOr, OperatorMethod: null } binary => MatchFiniteGuard(binary, value),
            IBinaryOperation binary => MatchComparison(binary, value),
            _ => MatchPredicate(operation, value)
        };
    }

    private MathGuardMatch? MatchEnumDefinition(IOperation condition)
    {
        if (MathGuardOperationFacts.UnwrapNegation(condition, out var negated) is not IInvocationOperation invocation ||
            !negated || invocation.TargetMethod is not { Name: "IsDefined", IsStatic: true, IsGenericMethod: true } method ||
            !_facts.IsEnumType(method.ContainingType) || invocation.Arguments.Length != 1)
            return null;

        var value = MathGuardOperationFacts.Unwrap(invocation.Arguments[0].Value);
        return _facts.SymbolEquals(value.Type, method.Parameters[0].Type)
            ? CreateMatch(MathGuardKind.ThrowIfNotDefined, value)
            : null;
    }

    private MathGuardMatch? MatchSpanShape(IOperation condition)
    {
        if (condition is IPropertyReferenceOperation { Property.Name: "IsEmpty", Instance: { } emptySpan } && _facts.IsSpan(emptySpan.Type))
            return CreateMatch(MathGuardKind.ThrowIfEmpty, emptySpan);

        if (condition is not IBinaryOperation { OperatorMethod: null } comparison || MathGuardOperationFacts.Unwrap(comparison.LeftOperand) is not IPropertyReferenceOperation { Property.Name: "Length", Instance: { } span } || !_facts.IsSpan(span.Type))
            return null;

        var right = MathGuardOperationFacts.Unwrap(comparison.RightOperand);
        if (right.Type?.SpecialType != SpecialType.System_Int32)
            return null;

        if (_facts.IsZero(right) &&
            comparison.OperatorKind is BinaryOperatorKind.Equals or BinaryOperatorKind.LessThanOrEqual)
            return CreateMatch(MathGuardKind.ThrowIfEmpty, span);

        return comparison.OperatorKind == BinaryOperatorKind.NotEquals
            ? CreateMatch(MathGuardKind.ThrowIfLengthMismatch, span, right)
            : null;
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

        if (invocation.Instance is ILocalReferenceOperation { Local.RefKind: not RefKind.None } or IParameterReferenceOperation { Parameter.RefKind: not RefKind.None } || !_facts.IsInterval(invocation.TargetMethod.ContainingType))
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

        var right = MathGuardOperationFacts.UnwrapComparisonOperand(binary.RightOperand);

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
            BinaryOperatorKind.Equals when _facts.IsKnownNumericType(value.Type) => MathGuardKind.ThrowIfNotNonZeroFinite,
            BinaryOperatorKind.LessThan => MathGuardKind.ThrowIfNotNonNegativeFinite,
            BinaryOperatorKind.LessThanOrEqual => MathGuardKind.ThrowIfNotPositiveFinite,
            _ => MathGuardKind.Unknown
        };

        return CreateMatch(kind, value);
    }

    private MathGuardMatch? MatchBounds(IOperation operation, IOperation value)
    {
        if (!_facts.IsKnownNumericType(value.Type))
            return null;

        var condition = MathGuardOperationFacts.UnwrapNegation(operation, out var negated);
        if (condition is not IBinaryOperation { OperatorMethod: null } compound ||
            compound.OperatorKind != (negated ? BinaryOperatorKind.ConditionalAnd : BinaryOperatorKind.ConditionalOr) ||
            MathGuardOperationFacts.Unwrap(compound.LeftOperand) is not IBinaryOperation left ||
            MathGuardOperationFacts.Unwrap(compound.RightOperand) is not IBinaryOperation right ||
            Comparison(left, value) is not { } first ||
            Comparison(right, value) is not { } second)
            return null;

        var lower = negated ? BinaryOperatorKind.GreaterThanOrEqual : BinaryOperatorKind.LessThan;
        var upper = negated ? BinaryOperatorKind.LessThanOrEqual : BinaryOperatorKind.GreaterThan;
        if (first.Kind == upper && second.Kind == lower)
            (first, second) = (second, first);
        if (first.Kind != lower || second.Kind != upper)
            return null;

        if (first.Bound.Syntax is not ExpressionSyntax minimum || second.Bound.Syntax is not ExpressionSyntax maximum ||
            value.Syntax is not ExpressionSyntax syntax)
            return null;

        // Generic inference must not substitute a promoted numeric type.
        if (!_facts.SymbolEquals(value.Type, first.Bound.Type) || !_facts.SymbolEquals(value.Type, second.Bound.Type))
            return null;

        return new MathGuardMatch(negated ? MathGuardKind.ThrowIfNotInRange : MathGuardKind.ThrowIfOutsideBounds,
            syntax, minimum, maximum);
    }
    // With no actualValue, both expressions are evaluated exactly once in source order.
    // Avoid reordering effectful operands or changing the comparison's numeric type.
    private MathGuardMatch? MatchDirectPredicate(IOperation condition)
    {
        if (MathGuardOperationFacts.UnwrapNegation(condition, out var negated) is not IInvocationOperation invocation ||
            Predicate(invocation, requireStable: false) is not { } predicate ||
            !_facts.IsKnownNumericType(predicate.Value.Type))
            return null;

        var kind = (predicate.Name, negated) switch
        {
            ("IsNaN", false) => MathGuardKind.ThrowIfIsNaN,
            ("IsFinite", true) => MathGuardKind.ThrowIfNotFinite,
            ("IsInfinity", false) => MathGuardKind.ThrowIfIsInfinity,
            ("IsInteger", true) => MathGuardKind.ThrowIfNotInteger,
            ("IsPow2", true) => MathGuardKind.ThrowIfNotPowerOfTwo,
            ("IsEvenInteger", false) => MathGuardKind.ThrowIfEven,
            ("IsOddInteger", false) => MathGuardKind.ThrowIfOdd,
            _ => MathGuardKind.Unknown
        };

        return CreateMatch(kind, predicate.Value);
    }
    private MathGuardMatch? MatchDirectComparison(IOperation operation)
    {
        if (operation is not IBinaryOperation binary || binary.IsLifted ||
            !MathGuardOperationFacts.IsComparison(binary.OperatorKind))
            return null;

        var left = MathGuardOperationFacts.Unwrap(binary.LeftOperand);
        var right = MathGuardOperationFacts.Unwrap(binary.RightOperand);
        if ((!_facts.IsKnownNumericType(left.Type) && !(left.Type is ITypeParameterSymbol && _facts.IsGenericMathComparison(binary))) || !_facts.SymbolEquals(left.Type, right.Type) ||
            left is IConversionOperation || right is IConversionOperation)
            return null;

        var kind = binary.OperatorKind;
        var zero = _facts.IsZero(right);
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

        return CreateMatch(method, left, zero ? null : right);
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

    private (string Name, IOperation Value)? Predicate(IInvocationOperation invocation, bool requireStable = true)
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

        if ((requireStable && !_facts.IsStable(value)) || !_facts.SymbolEquals(value.Type, method.Parameters[0].Type))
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

        var left = MathGuardOperationFacts.UnwrapComparisonOperand(binary.LeftOperand);
        var right = MathGuardOperationFacts.UnwrapComparisonOperand(binary.RightOperand);

        var reversed = !MathGuardOperationFacts.Same(left, value);

        if (reversed && !MathGuardOperationFacts.Same(right, value))
            return null;

        var bound = reversed ? left : right;
        var zero = _facts.IsZero(bound);

        if (!zero && (!_facts.IsStable(bound) || !_facts.SymbolEquals(value.Type, bound.Type)))
            return null;

        if (reversed && (value.Type is ITypeParameterSymbol || (binary.OperatorMethod is not null && !_facts.IsKnownNumericType(value.Type))))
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