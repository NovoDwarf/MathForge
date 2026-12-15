using MathForge.Numerics.Exceptions;
using MathForge.Numerical.SpecialFunctions.Harmonic;
using MathForge.Numerics.Constants;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.PowerLaw;

/// <summary>Generates random samples from a finite power law on ranks starting at one.</summary>
public sealed class ZipfSampler
{
	private readonly long _n;

	private readonly double _s;
	private readonly double _integralLower;
	private readonly double _integralUpper;
	private readonly double _squeeze;
	
	private readonly bool _useFallback;
	
	private readonly Lazy<double> _normalization;
	
	/// <summary>Initializes the zipf sampler.</summary>
	public ZipfSampler(long n, double s)
	{
		MathArgumentException.ThrowIfNegativeOrZero(n);
		MathArgumentException.ThrowIfGreaterThan(n, Floats.DoubleMaxSafeInteger);

		MathArgumentException.ThrowIfNotFinite(s);
		MathArgumentException.ThrowIfNegativeOrZero(s);

		_n = n;
		_s = s;

		_normalization = new Lazy<double>(() => GeneralizedHarmonicNumber.Calculate(n, s));

		_integralLower = Integral(1.5) - 1.0;
		_integralUpper = Integral(n + 0.5);

		_squeeze = 2.0 - InverseIntegral(Integral(2.5) - Density(2.0));

		_useFallback = !double.IsFinite(_integralLower) || !double.IsFinite(_integralUpper) || !double.IsFinite(_squeeze) || _integralUpper <= _integralLower;
	}

	#region Sampling

	/// <summary>Draws a sample using the supplied random source.</summary>
	public long Sample(IRandom random)
	{
		ArgumentNullException.ThrowIfNull(random);

		if (_n == 1)
			return 1;

		if (_useFallback)
			return SampleInverse(random);

		while (true)
		{
			var u = double.Lerp(_integralUpper, _integralLower, random.NextDouble());
			var x = InverseIntegral(u);

			if (!double.IsFinite(x))
				return SampleInverse(random);

			var rounded = Math.Floor(x + 0.5);
			var k = (long)Math.Clamp(rounded, 1.0, _n);

			if (k - x <= _squeeze || u >= Integral(k + 0.5) - Density(k))
				return k;
		}
	}

	/// <summary>Fills the destination with random samples.</summary>
	public void Fill(IRandom random, Span<long> destination)
	{
		ArgumentNullException.ThrowIfNull(random);

		if (_n == 1)
		{
			destination.Fill(1);
			return;
		}

		for (var i = 0; i < destination.Length; i++)
			destination[i] = Sample(random);
	}

	private long SampleInverse(IRandom random) 
		=> ZipfFunctions.Quantile(random.NextDouble(), _n, _s, _normalization.Value);

	#endregion

	private double Density(double x) 
		=> Math.Exp(-_s * Math.Log(x));

	#region Numerical Helpers

	private double Integral(double x)
	{
		var logX = Math.Log(x);
		var exponent = 1.0 - _s;

		return logX * ExpM1OverX(exponent * logX);
	}

	private double InverseIntegral(double x)
	{
		var exponent = 1.0 - _s;
		var value = exponent * x;

		if (value <= -1.0)
			return double.PositiveInfinity;

		return Math.Exp(x * Log1POverX(value));
	}

	private static double ExpM1OverX(double x)
	{
		if (Math.Abs(x) < 1e-5)
			return 1.0 + x * (0.5 + x * (1.0 / 6.0 + x * (1.0 / 24.0 + x / 120.0)));

		return double.ExpM1(x) / x;
	}

	private static double Log1POverX(double x)
	{
		if (Math.Abs(x) < 1e-5)
			return 1.0 - x * (0.5 - x * (1.0 / 3.0 - x * (0.25 - x / 5.0)));

		return double.LogP1(x) / x;
	}

	#endregion
}
