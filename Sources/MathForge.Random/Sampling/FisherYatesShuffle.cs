using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Random.Sampling;

/// <summary>Generates a permutation by swapping elements with randomly selected positions.</summary>
public static class FisherYatesShuffle
{
	/// <summary>Permutes the supplied elements in place using the given random stream.</summary>
	/// <typeparam name="T">Numeric representation of a sample.</typeparam>
	/// <param name="values">Elements to permute in place.</param>
	/// <param name="generator">Random stream that selects each swap.</param>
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