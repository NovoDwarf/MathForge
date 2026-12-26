using MathForge.Numerics;
using MathForge.Numerics.Exceptions;
using System.Numerics;
using MathForge.Random.Abstractions;

namespace MathForge.Sampling;

public static class UniformSampler
{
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
