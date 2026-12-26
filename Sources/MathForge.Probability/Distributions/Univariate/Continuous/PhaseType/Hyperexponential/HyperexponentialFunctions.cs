using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;
using MathForge.Numerics;

namespace MathForge.Distributions.Univariate.Continuous.PhaseType.Hyperexponential;

/// <summary>
/// Provides probability functions and statistical characteristics
/// of a hyperexponential distribution.
/// </summary>
/// <typeparam name="T">The floating-point type.</typeparam>
public sealed partial class HyperexponentialFunctions<T> where T : IFloatingPointIeee754<T>, IMinMaxValue<T>
{
	private readonly T[] _probabilities;
	private readonly T[] _rates;
	private readonly T[] _logProbabilities;
	private readonly T[] _logRates;
	
	private readonly T _logMinimumRate;
	private readonly T _logMaximumRate;
	private readonly T _normalizedMean;
	private readonly T _normalizedStandardDeviation;
	private readonly T _logMean;
	private readonly T _logStandardDeviation;

	/// <summary>Initializes the hyperexponential functions.</summary>
	public HyperexponentialFunctions(IReadOnlyList<T> probabilities, IReadOnlyList<T> rates)
	{
		MathGuard.ThrowIfNull(probabilities);
		MathGuard.ThrowIfNull(rates);

		MathGuard.ThrowIfZero(probabilities.Count);
		MathGuard.ThrowIfNotEquals(probabilities.Count, rates.Count);

		var count = probabilities.Count;

		var weights = new T[count];
		_rates = new T[count];
		_logProbabilities = new T[count];
		_logRates = new T[count];

		for (var i = 0; i < count; i++)
		{
			var rate = rates[i];

			MathGuard.ThrowIfNotFinite(rate);
			MathGuard.ThrowIfNegativeOrZero(rate);

			weights[i] = probabilities[i];
			_rates[i] = rate;
			_logRates[i] = T.Log(rate);
		}

		_probabilities = ProbabilityWeights.Normalize<T>(weights);

		var minimumRate = T.PositiveInfinity;
		var maximumRate = T.Zero;
		var activeCount = 0;

		for (var i = 0; i < count; i++)
		{
			_logProbabilities[i] = T.Log(_probabilities[i]);
			
			if (T.IsZero(_probabilities[i]))
				continue;

			minimumRate = T.Min(minimumRate, _rates[i]);
			maximumRate = T.Max(maximumRate, _rates[i]);

			activeCount++;
		}

		MinimumRate = minimumRate;
		MaximumRate = maximumRate;
		ActiveComponentCount = activeCount;

		_logMinimumRate = T.Log(MinimumRate);
		_logMaximumRate = T.Log(MaximumRate);

		Probabilities = Array.AsReadOnly(_probabilities);
		Rates = Array.AsReadOnly(_rates);

		var normalized = CalculateNormalizedMoments();

		_normalizedMean = normalized.Mean;
		_normalizedStandardDeviation = normalized.StandardDeviation;

		_logMean = T.Log(_normalizedMean) - _logMinimumRate;
		_logStandardDeviation = T.Log(_normalizedStandardDeviation) - _logMinimumRate;

		StandardDeviation = T.Exp(_logStandardDeviation);

		Moments = new UnivariateMoments<T>(
			Mean: T.Exp(_logMean),
			Variance: T.Exp(Numbers<T>.Two * _logStandardDeviation),
			Skewness: normalized.Skewness,
			ExcessKurtosis: normalized.ExcessKurtosis);
	}

	/// <summary>The normalized component probabilities.</summary>
	public IReadOnlyList<T> Probabilities { get; }

	/// <summary>The component rates.</summary>
	public IReadOnlyList<T> Rates { get; }

	/// <summary>The total number of components.</summary>
	public int ComponentCount => _rates.Length;

	/// <summary>The number of components with positive probabilities.</summary>
	public int ActiveComponentCount { get; }

	/// <summary>The smallest active component rate.</summary>
	public T MinimumRate { get; }

	/// <summary>The largest active component rate.</summary>
	public T MaximumRate { get; }

	/// <summary>
	/// Indicates whether the mixture reduces to an exponential distribution.
	/// </summary>
	public bool IsExponential => NumericUtils.AreEqual(MinimumRate, MaximumRate);

	#region Support

	/// <summary>The lower bound of the distribution support.</summary>
	public T Minimum => T.Zero;

	/// <summary>The upper bound of the distribution support.</summary>
	public T Maximum => T.PositiveInfinity;

	#endregion

	#region Characteristics

	/// <summary>The arithmetic mean.</summary>
	public T Mean => Moments.Mean;

	/// <summary>Gets the time at which the cumulative probability reaches one half.</summary>
	public T Median => Quantile(Fractions<T>.Half);

	/// <summary>Gets zero, where the mixture density reaches its maximum.</summary>
	public T Mode => T.Zero;

	/// <summary>The standard deviation.</summary>
	public T StandardDeviation { get; }

	/// <summary>The coefficient of variation.</summary>
	public T CoefficientOfVariation => _normalizedStandardDeviation / _normalizedMean;

	/// <summary>The univariate moment characteristics.</summary>
	public UnivariateMoments<T> Moments { get; }

	#endregion

	private T EvaluateLogSurvival(T x)
	{
		var result = T.NegativeInfinity;

		for (var i = 0; i < ComponentCount; i++)
		{
			if (T.IsZero(_probabilities[i]))
				continue;

			var term = T.FusedMultiplyAdd(-_rates[i], x, _logProbabilities[i]);

			result = LogMath.LogAddExp(result, term);
		}

		return T.Min(T.Zero, result);
	}

	private static class Constants
	{
		/// <summary>
		/// The relative argument threshold for evaluating
		/// the moment generating function near zero (1/8).
		/// </summary>
		public static readonly T MgfThreshold = T.One / Numbers<T>.Eight;
	}
}
