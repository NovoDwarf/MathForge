using System.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.Hypergeometric;

/// <summary>Generates random samples from the success count in a sample drawn without replacement.</summary>
public static class HypergeometricSampler
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static TInteger Sample<TInteger>(IRandom random, TInteger populationSize, TInteger successStates, TInteger draws)
		where TInteger : IBinaryInteger<TInteger>
	{
		return TInteger.CreateChecked(Sample(
				random: random,
				populationSize: long.CreateChecked(populationSize),
				successStates: long.CreateChecked(successStates),
				draws: long.CreateChecked(draws)));
	}

	/// <summary>Draws a sample using the supplied random source.</summary>
	public static long Sample(IRandom random, long populationSize, long successStates, long draws)
	{
		ArgumentNullException.ThrowIfNull(random);
		MathArgumentException.ThrowIfNegativeOrZero(populationSize);

		MathArgumentException.ThrowIfNegative(successStates);
		MathArgumentException.ThrowIfGreaterThan(successStates, populationSize);

		MathArgumentException.ThrowIfNegative(draws);
		MathArgumentException.ThrowIfGreaterThan(draws, populationSize);

		return SampleCore(random, populationSize, successStates, draws);
	}

	private static long SampleCore(IRandom random, long population, long successes, long draws)
	{
		if (draws == 0 || successes == 0)
			return 0;

		if (successes == population)
			return draws;

		if (draws == population)
			return successes;

		if (draws > population / 2)
			return successes - SampleCore(random, population, successes, population - draws);

		// Count failures instead of successes.
		if (successes > population / 2)
			return draws - SampleCore(random, population, population - successes, draws);

		// Exchange the roles of successes and draws.
		if (successes < draws)
			return SampleCore(random, population, draws, successes);

		var result = 0L;

		for (var i = 0L; i < draws; i++)
		{
			if (successes == 0)
				break;

			if (successes == population)
			{
				result += draws - i;
				break;
			}

			var index = NextBelow(random, (ulong)population);

			if (index < (ulong)successes)
			{
				result++;
				successes--;
			}

			population--;
		}

		return result;
	}

	private static ulong NextBelow(IRandom random, ulong bound)
	{
		var threshold = unchecked(0UL - bound) % bound;

		ulong value;

		do
		{
			value = random.NextUInt64();
		}
		while (value < threshold);

		return value % bound;
	}
}
