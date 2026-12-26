using System.Numerics;
using MathForge.Distributions.Univariate.Continuous.Gamma;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Summation;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Continuous.PhaseType.Hypoexponential;

/// <summary>Generates random samples from the sum of independent exponential waiting times with possibly repeated rates.</summary>
internal static class HypoexponentialSampler<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static T Sample(IRandom random, IReadOnlyList<T> rates)
	{
		MathGuard.ThrowIfNull(random);
		MathGuard.ThrowIfNull(rates);

		MathGuard.ThrowIfZero(rates.Count);

		var firstRate = rates[0];
		var isErlang = true;

		foreach (var rate in rates)
		{
			MathGuard.ThrowIfNotFinite(rate);
			MathGuard.ThrowIfNegativeOrZero(rate);

			isErlang &= NumericUtils.AreEqual(rate, firstRate);
		}

		return Sample(random, rates, isErlang);
	}

	/// <summary>Draws a sample using the supplied random source.</summary>
	internal static T Sample(IRandom random, IReadOnlyList<T> rates, bool isErlang)
	{
		MathGuard.ThrowIfNull(random);

		if (rates.Count == 1)
			return ExponentialSampler.Sample(random, rates[0]);

		if (isErlang)
		{
			var logSample = GammaSampler<T>.SampleLog(random, T.CreateChecked(rates.Count)) - T.Log(rates[0]);
			return T.Exp(logSample);
		}

		var sum = new CompensatedSum<T>();
		
		foreach (var rate in rates)
		{
			sum.Add(ExponentialSampler.Sample(random, rate));
			
			if (T.IsPositiveInfinity(sum.Value))
				break;
		}

		return sum.Value;
	}
}
