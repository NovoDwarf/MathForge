using MathForge.Numerics.Exceptions;
using System.Numerics;
using MathForge.Distributions.Univariate.Continuous.Gamma;
using MathForge.Distributions.Univariate.Discrete.Categorical;
using MathForge.Numerics.Summation;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Continuous.PhaseType.Hyperexponential;

/// <summary>Samples an exponential component from an already normalized mixture.</summary>
internal sealed class HyperexponentialSampler<T> where T : IFloatingPointIeee754<T>, IMinMaxValue<T>
{
	private readonly T[] _rates;
	private readonly T[] _cumulativeProbabilities;

	private HyperexponentialSampler(T[] rates, T[] cumulativeProbabilities)
	{
		_rates = rates;
		_cumulativeProbabilities = cumulativeProbabilities;
	}

	/// <summary>Builds a sampling table for positive weights only.</summary>
	internal static HyperexponentialSampler<T> Create(HyperexponentialFunctions<T> mixture)
	{
		if (mixture.IsExponential)
			return new HyperexponentialSampler<T>([mixture.MinimumRate], []);

		var rates = new T[mixture.ActiveComponentCount];
		var cumulative = new T[rates.Length];
		var total = new CompensatedSum<T>();
		var index = 0;
		
		for (var i = 0; i < mixture.ComponentCount; i++)
		{
			var weight = mixture.Probabilities[i];
			if (T.IsZero(weight))
				continue;

			total.Add(weight);
			cumulative[index] = total.Value;
			rates[index++] = mixture.Rates[i];
		}

		// Conversion from a lower precision type can leave the weights slightly off unity.
		for (var i = 0; i < cumulative.Length - 1; i++)
			cumulative[i] = T.Min(T.One, cumulative[i] / total.Value);

		cumulative[^1] = T.One;
		return new HyperexponentialSampler<T>(rates, cumulative);
	}

	/// <summary>Draws a component and then its exponential waiting time.</summary>
	public T Sample(IRandom random)
	{
		MathGuard.ThrowIfNull(random);
		var index = _rates.Length == 1 ? 0 : CategoricalSampler<T>.Sample(random, _cumulativeProbabilities);
		return ExponentialSampler.Sample(random, _rates[index]);
	}
}
