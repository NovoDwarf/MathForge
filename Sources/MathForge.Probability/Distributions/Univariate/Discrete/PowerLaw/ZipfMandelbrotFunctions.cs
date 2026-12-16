using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.PowerLaw;

/// <summary>Evaluates probability functions for a finite power law on shifted positive ranks.</summary>
public sealed partial class ZipfMandelbrotFunctions<TReal> where TReal : IFloatingPointIeee754<TReal>
{
	private readonly TReal[] _logPrefix;
	private readonly TReal[] _logSuffix;

	private readonly TReal _shift;
	private readonly TReal _logScaledNormalization;

	private readonly Lazy<UnivariateMoments<TReal>> _moments;
	private readonly Lazy<TReal> _entropy;

	/// <summary>Initializes the zipf mandelbrot functions.</summary>
	public ZipfMandelbrotFunctions(int n, TReal s, TReal q)
	{
		MathArgumentException.ThrowIfNegativeOrZero(n);
		MathArgumentException.ThrowIfGreaterThan(n, Array.MaxLength - 2);

		MathArgumentException.ThrowIfNotFinite(s);
		MathArgumentException.ThrowIfNegativeOrZero(s);

		MathArgumentException.ThrowIfNotFinite(q);
		MathArgumentException.ThrowIfLessThanOrEqual(q, -TReal.One);

		N = n;
		S = s;
		Q = q;

		_shift = TReal.One + q;

		_logPrefix = new TReal[n + 2];
		_logSuffix = new TReal[n + 2];

		BuildTables();

		_logScaledNormalization = _logPrefix[N];

		_moments = new Lazy<UnivariateMoments<TReal>>(CalculateMoments);
		_entropy = new Lazy<TReal>(CalculateEntropy);
	}

	/// <summary>The largest rank.</summary>
	public int N { get; }

	/// <summary>The power law exponent.</summary>
	public TReal S { get; }

	/// <summary>The shift applied to each rank.</summary>
	public TReal Q { get; }

	/// <summary>The natural logarithm of the normalizing factor.</summary>
	public TReal LogNormalization => _logScaledNormalization - S * TReal.Log(_shift);

	#region Characteristics

	/// <summary>The mean, variance, skewness and excess kurtosis.</summary>
	public UnivariateMoments<TReal> Moments => _moments.Value;

	/// <summary>The Shannon entropy.</summary>
	public TReal Entropy => _entropy.Value;

	#endregion

	/// <summary>Draws a sample using the supplied random source.</summary>
	public int Sample(IRandom random) => ZipfMandelbrotSampler<TReal>.Sample(random, this);

	#region Numerical Helpers

	private TReal LogWeight(int k)
	{
		if (k == 1)
			return TReal.Zero;

		return -S * TReal.LogP1((TReal.CreateChecked(k) - TReal.One) / _shift);
	}

	private void BuildTables()
	{
		_logPrefix[0] = TReal.NegativeInfinity;

		for (var k = 1; k <= N; k++)
			_logPrefix[k] = LogMath.LogAddExp(_logPrefix[k - 1], LogWeight(k));

		_logSuffix[N + 1] = TReal.NegativeInfinity;

		for (var k = N; k >= 1; k--)
			_logSuffix[k] = LogMath.LogAddExp(_logSuffix[k + 1], LogWeight(k));
	}

	#endregion
}
