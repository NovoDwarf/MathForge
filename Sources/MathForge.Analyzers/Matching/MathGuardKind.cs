namespace MathForge.Analyzers.Matching;

public enum MathGuardKind
{
	Unknown,
	ThrowIfZero,
	ThrowIfNotZero,
	ThrowIfGreaterThan,
	ThrowIfGreaterThanOrEqual,
	ThrowIfNotFinite,
	ThrowIfIsInfinity,
	ThrowIfNotInteger,
	ThrowIfNotPowerOfTwo,
	ThrowIfIsNaN,
	ThrowIfEven,
	ThrowIfOdd,
	ThrowIfTrue,
	ThrowIfFalse,
	ThrowIfInRange,
	ThrowIfNotInRange,
	ThrowIfNotProbability,
	ThrowIfNotOpenProbability,
	ThrowIfNegative,
	ThrowIfLessThan,
	ThrowIfLessThanOrEqual,
	ThrowIfNegativeOrZero,
	ThrowIfPositive,
	ThrowIfPositiveOrZero,
	ThrowIfEquals,
	ThrowIfNotEquals,
	ThrowIfNotNonZeroFinite,
	ThrowIfNotNonNegativeFinite,
	ThrowIfNotPositiveFinite
}