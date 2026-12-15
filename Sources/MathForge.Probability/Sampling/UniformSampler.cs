using System.Numerics;
using MathForge.Random.Abstractions;

namespace MathForge.Sampling;

public static class UniformSampler
{
	public static double NextOpenUnit(IRandom random)
	{
		ArgumentNullException.ThrowIfNull(random);

		double value;

		do
		{
			value = random.NextDouble();
		}
		while (value <= 0.0 || value >= 1.0);

		return value;
	}

	public static T NextOpenUnit<T>(IRandom random) where T : IFloatingPointIeee754<T>
	{
		ArgumentNullException.ThrowIfNull(random);

		T value;

		do
		{
			value = random.NextFloatingPoint<T>();
		}
		while (value <= T.Zero || value >= T.One);

		return value;
	}
}