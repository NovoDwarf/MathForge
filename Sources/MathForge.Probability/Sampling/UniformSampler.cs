using MathForge.Numerics;
using MathForge.Numerics.Exceptions;
using System.Numerics;
using MathForge.Random.Abstractions;

namespace MathForge.Sampling;

/// <summary>Samples uniform probabilities for transformations with singular endpoints.</summary>
public static class UniformSampler
{
	/// <summary>Returns a uniform sample strictly between zero and one.</summary>
	/// <typeparam name="T">Numeric type used to represent the distribution values.</typeparam>
	/// <param name="random">Random stream from which to draw samples.</param>
	public static T NextOpenUnit<T>(IRandom random) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNull(random);

		T value;

		do
		{
			value = random.NextFloatingPoint<T>();
		}
		while (NumericUtils.LessThanOrEqual(value, T.Zero) || NumericUtils.GreaterThanOrEqual(value, T.One));

		return value;
	}
}
