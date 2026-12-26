using System.Numerics;

namespace MathForge.Characteristics.Reliability;

/// <summary>Provides upper-tail probabilities and their logarithms.</summary>
/// <typeparam name="T">Numeric type used to represent the distribution values.</typeparam>
public interface ISurvivalFunction<T> : ISurvivalFunction<T, T> where T : IFloatingPointIeee754<T>;

/// <summary>Provides upper-tail probabilities and their logarithms.</summary>
/// <typeparam name="TValue">Type of an outcome.</typeparam>
/// <typeparam name="TReal">Floating-point type for probabilities and statistics.</typeparam>
public interface ISurvivalFunction<TValue, TReal> where TReal : IFloatingPointIeee754<TReal>
{
	/// <summary>Returns the probability of an outcome strictly greater than the argument.</summary>
	/// <param name="x">Outcome at which to evaluate the distribution.</param>
	public TReal SurvivalFunction(TValue x);

	/// <summary>Returns the natural logarithm of the upper-tail probability.</summary>
	/// <param name="x">Outcome at which to evaluate the distribution.</param>
	public TReal LogSurvivalFunction(TValue x) => TReal.Log(SurvivalFunction(x));
}