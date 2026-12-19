using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerics.Constants;

namespace MathForge.Distributions.Univariate.Continuous.PhaseType.Hypoexponential;

/// <summary>
/// Provides probability, reliability and moment functions
/// for a hypoexponential distribution.
/// </summary>
/// <typeparam name="T">The floating-point type.</typeparam>
public sealed partial class HypoexponentialFunctions<T> where T : IFloatingPointIeee754<T>, IMinMaxValue<T>
{
	private readonly ExponentialRates<T> _rates;
	
	private readonly T _logNormalizedMean;
	private readonly T _logNormalizedVariance;
	private readonly T _logNormalizedStandardDeviation;
	private readonly T _logMean;
	private readonly T _logVariance;
	private readonly T _logStandardDeviation;
	
	private readonly Lazy<T> _mode;

	/// <summary>Initializes the hypoexponential functions.</summary>
	public HypoexponentialFunctions(IReadOnlyList<T> rates)
	{
		_rates = new ExponentialRates<T>(rates);

		var normalized = CalculateNormalizedMoments();

		_logNormalizedMean = T.Log(normalized.Mean);
		_logNormalizedVariance = T.Log(normalized.Variance);
		_logNormalizedStandardDeviation = Fractions<T>.Half * _logNormalizedVariance;
		_logMean = _logNormalizedMean - _rates.LogMinimum;
		_logStandardDeviation = _logNormalizedStandardDeviation - _rates.LogMinimum;
		_logVariance = Numbers<T>.Two * _logStandardDeviation;

		StandardDeviation = T.Exp(_logStandardDeviation);
		Moments = new UnivariateMoments<T>(T.Exp(_logMean), T.Exp(_logVariance), normalized.Skewness, normalized.ExcessKurtosis);

		_mode = new Lazy<T>(CalculateMode);
	}

	/// <summary>Gets the stage rates.</summary>
	public IReadOnlyList<T> Rates => _rates.Values;

	/// <summary>Gets the number of stages.</summary>
	public int StageCount => _rates.Count;

	/// <summary>Gets the smallest stage rate.</summary>
	public T MinimumRate => _rates.Minimum;

	/// <summary>Gets the largest stage rate.</summary>
	public T MaximumRate => _rates.Maximum;

	#region Classification

	/// <summary>Indicates whether the distribution is exponential.</summary>
	public bool IsExponential => StageCount == 1;

	/// <summary>Indicates whether the distribution is Erlang.</summary>
	public bool IsErlang => _rates.IsUniform;

	#endregion

	#region Support

	/// <summary>Gets the lower support boundary.</summary>
	public T Minimum => T.Zero;

	/// <summary>Gets the upper support boundary.</summary>
	public T Maximum => T.PositiveInfinity;

	#endregion

	#region Characteristics

	/// <summary>Gets the arithmetic mean.</summary>
	public T Mean => Moments.Mean;

	/// <summary>Gets the median.</summary>
	public T Median => Quantile(Fractions<T>.Half);

	/// <summary>Gets the mode.</summary>
	public T Mode => _mode.Value;

	/// <summary>Gets the variance.</summary>
	public T Variance => Moments.Variance;

	/// <summary>Gets the standard deviation.</summary>
	public T StandardDeviation { get; }

	/// <summary>Gets the skewness.</summary>
	public T Skewness => Moments.Skewness;

	/// <summary>Gets the kurtosis.</summary>
	public T Kurtosis => Moments.Kurtosis;

	/// <summary>Gets the excess kurtosis.</summary>
	public T ExcessKurtosis => Moments.ExcessKurtosis;

	/// <summary>Gets the coefficient of variation.</summary>
	public T CoefficientOfVariation
		=> T.Exp(_logNormalizedStandardDeviation - _logNormalizedMean);

	/// <summary>Gets the logarithmic mean.</summary>
	public T LogMean => _logMean;

	/// <summary>Gets the logarithmic variance.</summary>
	public T LogVariance => _logVariance;

	/// <summary>Gets the logarithmic standard deviation.</summary>
	public T LogStandardDeviation => _logStandardDeviation;

	/// <summary>Gets the univariate moment characteristics.</summary>
	public UnivariateMoments<T> Moments { get; }

	#endregion

	private T CalculateMode()
	{
		if (IsExponential)
			return T.Zero;

		if (IsErlang)
			return T.CreateChecked(StageCount - 1) / MinimumRate;

		return HypoexponentialTransitions.Mode<T>(_rates.Span);
	}
}
