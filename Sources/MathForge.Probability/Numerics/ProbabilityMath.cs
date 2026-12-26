using System.Numerics;
using MathForge.Numerics.Constants;

namespace MathForge.Numerics;

/// <summary>
/// Provides mathematical operations on probabilities
/// and reliability functions.
/// </summary>
public static class ProbabilityMath
{
	/// <summary>
	/// Calculates the logarithm of the hazard function.
	/// </summary>
	public static T LogHazard<T>(T logDensity, T logSurvival) where T : IFloatingPointIeee754<T> 
		=> logDensity - logSurvival;

	/// <summary>
	/// Calculates the cumulative hazard from the logarithm
	/// of the survival function.
	/// </summary>
	public static T CumulativeHazard<T>(T logSurvival) where T : IFloatingPointIeee754<T> 
		=> -logSurvival;

	/// <summary>
	/// Calculates the logarithm of a probability using
	/// its complementary probability when appropriate.
	/// </summary>
	public static T LogProbability<T>(T probability, T complement) where T : IFloatingPointIeee754<T> 
		=> NumericUtils.LessThanOrEqual(probability, Fractions<T>.Half)
			? T.Log(probability)
			: T.LogP1(-complement);
}