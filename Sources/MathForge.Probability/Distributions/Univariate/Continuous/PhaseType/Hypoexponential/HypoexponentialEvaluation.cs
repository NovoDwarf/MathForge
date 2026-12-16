using System.Numerics;

namespace MathForge.Distributions.Univariate.Continuous.PhaseType.Hypoexponential;

/// <summary>
/// Represents a joint evaluation of the hypoexponential distribution
/// in logarithmic space.
/// </summary>
public readonly record struct HypoexponentialEvaluation<T>(T LogDensity, T LogCdf, T LogSurvival) where T : IFloatingPointIeee754<T>
{
	/// <summary>The probability density.</summary>
	public T Density => T.Exp(LogDensity);

	/// <summary>The cumulative probability.</summary>
	public T Cdf => T.Exp(LogCdf);

	/// <summary>The survival probability.</summary>
	public T Survival => T.Exp(LogSurvival);

	/// <summary>An undefined evaluation.</summary>
	public static HypoexponentialEvaluation<T> NaN
		=> new(T.NaN, T.NaN, T.NaN);

	/// <summary>An evaluation below the distribution support.</summary>
	public static HypoexponentialEvaluation<T> BelowSupport
		=> new(T.NegativeInfinity, T.NegativeInfinity, T.Zero);

	/// <summary>An evaluation above the distribution support.</summary>
	public static HypoexponentialEvaluation<T> AboveSupport
		=> new(T.NegativeInfinity, T.Zero, T.NegativeInfinity);
}
