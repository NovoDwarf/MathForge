using System.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.Hypergeometric;

/// <summary>Generates random samples from the number of failures before a target success count when sampling without replacement.</summary>
public static class NegativeHypergeometricSampler
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static TInteger Sample<TInteger>(IRandom random, TInteger successes, TInteger failures, TInteger requiredSuccesses)
		where TInteger : IBinaryInteger<TInteger>
	{
		return TInteger.CreateChecked(
			Sample(
				random: random,
				successes: long.CreateChecked(successes),
				failures: long.CreateChecked(failures),
				requiredSuccesses: long.CreateChecked(requiredSuccesses)));
	}

	/// <summary>Draws a sample using the supplied random source.</summary>
	public static long Sample(IRandom random, long successes, long failures, long requiredSuccesses)
	{
		ArgumentNullException.ThrowIfNull(random);
		MathArgumentException.ThrowIfNegativeOrZero(successes);
		MathArgumentException.ThrowIfNegative(failures);

		MathArgumentException.ThrowIfNegativeOrZero(requiredSuccesses);
		MathArgumentException.ThrowIfGreaterThan(requiredSuccesses, successes);

		_ = checked(successes + failures);

		if (failures == 0)
			return 0;

		if (successes == 1)
			return (long)NextBelow(random, (ulong)failures + 1);

		var complementarySuccesses = successes - requiredSuccesses + 1;

		if (complementarySuccesses < requiredSuccesses)
			return failures - SampleCore(random, successes, failures, complementarySuccesses);

		return SampleCore(random, successes, failures, requiredSuccesses);
	}

	private static long SampleCore(IRandom random, long successes, long failures, long requiredSuccesses)
	{
		var result = 0L;

		while (requiredSuccesses > 0 && failures > 0)
		{
			var population = successes + failures;
			var index = NextBelow(random, (ulong)population);

			if (index < (ulong)successes)
			{
				successes--;
				requiredSuccesses--;
			}
			else
			{
				failures--;
				result++;
			}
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
