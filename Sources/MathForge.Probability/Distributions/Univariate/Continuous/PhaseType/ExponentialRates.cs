using System.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Distributions.Univariate.Continuous.PhaseType;

/// <summary>
/// Stores exponential rates and their normalized representations.
/// </summary>
internal sealed class ExponentialRates<T> where T : IFloatingPointIeee754<T>
{
	private readonly T[] _values;
	private readonly T[] _logarithms;
	private readonly T[] _logNormalizedScales;

	/// <summary>Initializes the exponential rates.</summary>
	public ExponentialRates(IReadOnlyList<T> rates)
	{
		ArgumentNullException.ThrowIfNull(rates);
		MathArgumentException.ThrowIfZero(rates.Count);

		_values = new T[rates.Count];
		_logarithms = new T[rates.Count];
		_logNormalizedScales = new T[rates.Count];

		var minimum = T.PositiveInfinity;
		var maximum = T.Zero;

		for (var i = 0; i < rates.Count; i++)
		{
			var rate = rates[i];

			MathArgumentException.ThrowIfNotFinite(rate);
			MathArgumentException.ThrowIfNegativeOrZero(rate);

			_values[i] = rate;
			_logarithms[i] = T.Log(rate);

			minimum = T.Min(minimum, rate);
			maximum = T.Max(maximum, rate);
		}

		Minimum = minimum;
		Maximum = maximum;

		LogMinimum = T.Log(minimum);
		LogMaximum = T.Log(maximum);

		for (var i = 0; i < Count; i++)
			_logNormalizedScales[i] = LogMath.LogRatio(Minimum, _values[i]);
		
		Values = Array.AsReadOnly(_values);
	}

	/// <summary>Gets the number of rates.</summary>
	public int Count => _values.Length;

	/// <summary>Gets the logarithm of the smallest rate.</summary>
	public T LogMinimum { get; }

	/// <summary>Gets the logarithm of the largest rate.</summary>
	public T LogMaximum { get; }

	/// <summary>Gets the read-only collection of rates.</summary>
	public IReadOnlyList<T> Values { get; }

	/// <summary>Gets the rate values.</summary>
	public ReadOnlySpan<T> Span => _values;

	/// <summary>Gets the logarithmic rate values.</summary>
	public ReadOnlySpan<T> Logarithms => _logarithms;

	/// <summary>Gets the logarithmic normalized scales.</summary>
	public ReadOnlySpan<T> LogNormalizedScales => _logNormalizedScales;

	/// <summary>Gets a rate by its index.</summary>
	public T this[int index] => _values[index];

	/// <summary>Indicates whether all rates are equal.</summary>
	public bool IsUniform => Minimum == Maximum;

	#region Support

	/// <summary>Gets the smallest rate.</summary>
	public T Minimum { get; }

	/// <summary>Gets the largest rate.</summary>
	public T Maximum { get; }

	#endregion

	/// <summary>Gets a normalized scale by its index.</summary>
	[Pure]
	public T NormalizedScale(int index)
		=> Minimum / _values[index];
}
