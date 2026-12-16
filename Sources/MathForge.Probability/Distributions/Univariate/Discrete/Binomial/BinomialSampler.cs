using System.Numerics;
using MathForge.Distributions.Univariate.Continuous.Beta;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.Binomial;

/// <summary>Generates random samples from the success count in independent trials with a common success probability.</summary>
public static class BinomialSampler<TReal> where TReal : IFloatingPointIeee754<TReal>
{
	private static readonly TReal InversionThreshold = TReal.CreateChecked(30);

	#region Sampling

	/// <summary>Draws a sample using the supplied random source.</summary>
	public static TInteger Sample<TInteger>(IRandom random, TInteger trials, TReal probability) where TInteger : IBinaryInteger<TInteger>
		=> TInteger.CreateChecked(Sample(random, int.CreateChecked(trials), probability));

	/// <summary>Draws a sample using the supplied random source.</summary>
	public static int Sample(IRandom random, int trials, TReal probability)
	{
		ArgumentNullException.ThrowIfNull(random);
		MathArgumentException.ThrowIfNegative(trials);

		MathArgumentException.ThrowIfNotProbability(probability);

		if (trials == 0 || probability == TReal.Zero)
			return 0;

		if (probability == TReal.One)
			return trials;

		// Reflection reduces the probability to [0, 0.5].
		if (probability > Fractions<TReal>.Half)
			return trials - SampleCore(random, trials, TReal.One - probability);

		return SampleCore(random, trials, probability);
	}

	private static int SampleCore(IRandom random, int n, TReal p)
	{
		var result = 0;

		while (n > 0)
		{
			if (p <= TReal.Zero)
				return result;

			if (p >= TReal.One)
				return result + n;

			if (p > Fractions<TReal>.Half)
				return result + n - SampleCore(random, n, TReal.One - p);

			if (TReal.CreateChecked(n) * p < InversionThreshold)
				return result + SampleInversion(random, n, p);

			var a = n / 2 + 1;
			var b = n - a + 1;

			var y = BetaSampler<TReal>.Sample(random, TReal.CreateChecked(a), TReal.CreateChecked(b));

			if (y > p)
			{
				n = a - 1;
				p /= y;
			}
			else
			{
				result += a;
				n = b - 1;
				p = (p - y) / (TReal.One - y);
			}

			p = TReal.Clamp(p, TReal.Zero, TReal.One);
		}

		return result;
	}

	private static int SampleInversion(IRandom random, int n, TReal p)
	{
		var q = TReal.One - p;
		var mass = TReal.Exp(TReal.CreateChecked(n) * TReal.LogP1(-p));
		var odds = p / q;

		var originalProbability = random.NextFloatingPoint<TReal>();
		var u = originalProbability;
		var k = 0;

		while (u >= mass && k < n)
		{
			u -= mass;
			k++;
			mass *= ((TReal.CreateChecked(n - k) + TReal.One) / TReal.CreateChecked(k)) * odds;

			if (mass == TReal.Zero)
				return BinomialFunctions.Quantile(n, p, originalProbability);
		}

		return k;
	}

	#endregion
}
