namespace MathForge.Analyzers.Matching;

/// <summary>Identifies the MathGuard method matched by a guard analysis.</summary>
public enum MathGuardKind
{
	/// <summary>Indicates that no supported guard matched the expression.</summary>
	Unknown,
	/// <summary>Matches the ThrowIfZero guard.</summary>
	ThrowIfZero,
	/// <summary>Matches the ThrowIfNotZero guard.</summary>
	ThrowIfNotZero,
	/// <summary>Matches the ThrowIfGreaterThan guard.</summary>
	ThrowIfGreaterThan,
	/// <summary>Matches the ThrowIfGreaterThanOrEqual guard.</summary>
	ThrowIfGreaterThanOrEqual,
	/// <summary>Matches the ThrowIfNotFinite guard.</summary>
	ThrowIfNotFinite,
	/// <summary>Matches the ThrowIfIsInfinity guard.</summary>
	ThrowIfIsInfinity,
	/// <summary>Matches the ThrowIfNotInteger guard.</summary>
	ThrowIfNotInteger,
	/// <summary>Matches the ThrowIfNotPowerOfTwo guard.</summary>
	ThrowIfNotPowerOfTwo,
	/// <summary>Matches the ThrowIfIsNaN guard.</summary>
	ThrowIfIsNaN,
	/// <summary>Matches the ThrowIfEven guard.</summary>
	ThrowIfEven,
	/// <summary>Matches the ThrowIfOdd guard.</summary>
	ThrowIfOdd,
	/// <summary>Matches the ThrowIfTrue guard.</summary>
	ThrowIfTrue,
	/// <summary>Matches the ThrowIfFalse guard.</summary>
	ThrowIfFalse,
	/// <summary>Matches the ThrowIfInRange guard.</summary>
	ThrowIfInRange,
	/// <summary>Matches the ThrowIfNotInRange guard.</summary>
	ThrowIfNotInRange,
    /// <summary>Matches the ThrowIfOutsideBounds guard.</summary>
    ThrowIfOutsideBounds,
    /// <summary>Matches the ThrowIfEmpty guard.</summary>
    ThrowIfEmpty,
    /// <summary>Matches the ThrowIfLengthMismatch guard.</summary>
    ThrowIfLengthMismatch,
	/// <summary>Matches the ThrowIfNotProbability guard.</summary>
	ThrowIfNotProbability,
	/// <summary>Matches the ThrowIfNotOpenProbability guard.</summary>
	ThrowIfNotOpenProbability,
	/// <summary>Matches the ThrowIfNegative guard.</summary>
	ThrowIfNegative,
	/// <summary>Matches the ThrowIfLessThan guard.</summary>
	ThrowIfLessThan,
	/// <summary>Matches the ThrowIfLessThanOrEqual guard.</summary>
	ThrowIfLessThanOrEqual,
	/// <summary>Matches the ThrowIfNegativeOrZero guard.</summary>
	ThrowIfNegativeOrZero,
	/// <summary>Matches the ThrowIfPositive guard.</summary>
	ThrowIfPositive,
	/// <summary>Matches the ThrowIfPositiveOrZero guard.</summary>
	ThrowIfPositiveOrZero,
	/// <summary>Matches the ThrowIfEquals guard.</summary>
	ThrowIfEquals,
	/// <summary>Matches the ThrowIfNotEquals guard.</summary>
	ThrowIfNotEquals,
	/// <summary>Matches the ThrowIfNotNonZeroFinite guard.</summary>
	ThrowIfNotNonZeroFinite,
	/// <summary>Matches the ThrowIfNotNonNegativeFinite guard.</summary>
	ThrowIfNotNonNegativeFinite,
	/// <summary>Matches the ThrowIfNotPositiveFinite guard.</summary>
	ThrowIfNotPositiveFinite,
	/// <summary>Matches the ThrowIfNotDefined guard.</summary>
	ThrowIfNotDefined
}