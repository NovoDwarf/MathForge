using MathForge.Numerics.Exceptions;
using MathForge.Characteristics.Moments;
using MathForge.Numerics.Logarithmic;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.PowerLaw;

/// <summary>Evaluates probability functions for a finite power law on shifted positive ranks.</summary>
public sealed partial class ZipfMandelbrotFunctions
{
	private readonly double[] _logPrefix;
	private readonly double[] _logSuffix;
	
	private readonly double _shift;
	private readonly double _logScaledNormalization;
	
	private readonly Lazy<UnivariateMoments<double>> _moments;
	private readonly Lazy<double> _entropy;
	
	/// <summary>Initializes the zipf mandelbrot functions.</summary>
	public ZipfMandelbrotFunctions(int n, double s, double q)
	{
		MathArgumentException.ThrowIfNegativeOrZero(n);
		MathArgumentException.ThrowIfGreaterThan(n, Array.MaxLength - 2);

		MathArgumentException.ThrowIfNotFinite(s);
		MathArgumentException.ThrowIfNegativeOrZero(s);

		MathArgumentException.ThrowIfNotFinite(q);
		MathArgumentException.ThrowIfLessThanOrEqual(q, -1.0);

		N = n;
		S = s;
		Q = q;

		_shift = 1.0 + q;

		_logPrefix = new double[n + 2];
		_logSuffix = new double[n + 2];

		BuildTables();

		_logScaledNormalization = _logPrefix[N];

		_moments = new Lazy<UnivariateMoments<double>>(CalculateMoments);
		_entropy = new Lazy<double>(CalculateEntropy);
	}

	#region Parameters

	/// <summary>The largest rank.</summary>
	public int N { get; }

	/// <summary>The power law exponent.</summary>
	public double S { get; }

	/// <summary>The shift applied to each rank.</summary>
	public double Q { get; }

	/// <summary>The natural logarithm of the normalizing factor.</summary>
	public double LogNormalization => _logScaledNormalization - S * Math.Log(_shift);

	#endregion

	#region Characteristics

	/// <summary>The mean, variance, skewness and excess kurtosis.</summary>
	public UnivariateMoments<double> Moments => _moments.Value;

	/// <summary>The Shannon entropy.</summary>
	public double Entropy => _entropy.Value;

	#endregion

	/// <summary>Draws a sample using the supplied random source.</summary>
	public int Sample(IRandom random) => ZipfMandelbrotSampler.Sample(random, this);

	#region Numerical Helpers

	private double LogWeight(int k)
	{
		if (k == 1)
			return 0.0;

		return -S * double.LogP1((k - 1.0) / _shift);
	}

	private void BuildTables()
	{
		_logPrefix[0] = double.NegativeInfinity;

		for (var k = 1; k <= N; k++)
			_logPrefix[k] = LogMath.LogAddExp(_logPrefix[k - 1], LogWeight(k));

		_logSuffix[N + 1] = double.NegativeInfinity;

		for (var k = N; k >= 1; k--)
			_logSuffix[k] = LogMath.LogAddExp(_logSuffix[k + 1], LogWeight(k));
	}

	#endregion
}
