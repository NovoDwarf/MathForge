using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Random.Sampling;

public static class FisherYatesShuffle
{
	public static void Shuffle<T>(Span<T> values, IRandom generator)
	{
		MathGuard.ThrowIfNull(generator);

		for (var i = values.Length - 1; i > 0; i--)
		{
			var j = generator.Next(i + 1);

			(values[i], values[j]) = (values[j], values[i]);
		}
	}
}