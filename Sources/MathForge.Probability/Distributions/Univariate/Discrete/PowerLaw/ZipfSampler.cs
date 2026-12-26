using System.Numerics;
using MathForge.Numerical.SpecialFunctions.Harmonic;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.PowerLaw;

/// <summary>Generates random samples from a finite power law on ranks starting at one.</summary>
public sealed class ZipfSampler<TReal> where TReal : IFloatingPointIeee754<TReal>
{
	private static readonly TReal SeriesThreshold = TReal.CreateChecked(1e-5);

	private readonly long _n;

	private readonly TReal _s;
	private readonly TReal _integralLower;
	private readonly TReal _integralUpper;
	private readonly TReal _squeeze;

	private readonly bool _useFallback;

	private readonly Lazy<TReal> _normalization;

	/// <summary>Initializes the zipf sampler.</summary>
	public ZipfSampler(long n, TReal s)
	{
		MathGuard.ThrowIfNegativeOrZero(n);
		MathGuard.ThrowIfGreaterThan(n, long.CreateSaturating(Floats<TReal>.MaxSafeInteger));

		MathGuard.ThrowIfNotFinite(s);
		MathGuard.ThrowIfNegativeOrZero(s);

		_n = n;
		_s = s;

		_normalization = new Lazy<TReal>(() => GeneralizedHarmonicNumber<TReal>.Calculate(n, s));

		_integralLower = Integral(Fractions<TReal>.ThreeHalves) - TReal.One;
		_integralUpper = Integral(TReal.CreateChecked(n) + Fractions<TReal>.Half);

		_squeeze = Numbers<TReal>.Two - InverseIntegral(Integral(TReal.CreateChecked(2.5)) - Density(Numbers<TReal>.Two));

		_useFallback = !TReal.IsFinite(_integralLower) || !TReal.IsFinite(_integralUpper) ||
			!TReal.IsFinite(_squeeze) || NumericUtils.LessThanOrEqual(_integralUpper, _integralLower);
	}

	#region Sampling

	/// <summary>Draws a sample using the supplied random source.</summary>
	public long Sample(IRandom random)
	{
		MathGuard.ThrowIfNull(random);

		if (_n == 1)
			return 1;

		if (_useFallback)
			return SampleInverse(random);

		while (true)
		{
			var u = TReal.Lerp(_integralUpper, _integralLower, random.NextFloatingPoint<TReal>());
			var x = InverseIntegral(u);

			if (!TReal.IsFinite(x))
				return SampleInverse(random);

			var rounded = TReal.Floor(x + Fractions<TReal>.Half);
			var k = long.CreateChecked(TReal.Clamp(rounded, TReal.One, TReal.CreateChecked(_n)));

			if (NumericUtils.LessThanOrEqual(TReal.CreateChecked(k) - x, _squeeze) ||
				NumericUtils.GreaterThanOrEqual(u, Integral(TReal.CreateChecked(k) + Fractions<TReal>.Half) - Density(TReal.CreateChecked(k))))
				return k;
		}
	}

	/// <summary>Fills the destination with random samples.</summary>
	public void Fill(IRandom random, Span<long> destination)
	{
		MathGuard.ThrowIfNull(random);

		if (_n == 1)
		{
			destination.Fill(1);
			return;
		}

		for (var i = 0; i < destination.Length; i++)
			destination[i] = Sample(random);
	}

	private long SampleInverse(IRandom random)
		=> ZipfFunctions<TReal>.Quantile(random.NextFloatingPoint<TReal>(), _n, _s, _normalization.Value);

	#endregion

	private TReal Density(TReal x)
		=> TReal.Exp(-_s * TReal.Log(x));

	#region Numerical Helpers

	private TReal Integral(TReal x)
	{
		var logX = TReal.Log(x);
		var exponent = TReal.One - _s;

		return logX * ExpM1OverX(exponent * logX);
	}

	private TReal InverseIntegral(TReal x)
	{
		var exponent = TReal.One - _s;
		var value = exponent * x;

		if (NumericUtils.LessThanOrEqual(value, -TReal.One))
			return TReal.PositiveInfinity;

		return TReal.Exp(x * Log1POverX(value));
	}

	private static TReal ExpM1OverX(TReal x)
	{
		if (NumericUtils.LessThan(TReal.Abs(x), SeriesThreshold))
			return TReal.One + x * (Fractions<TReal>.Half + x * (TReal.One / Numbers<TReal>.Six + x * (TReal.One / TReal.CreateChecked(24) + x / TReal.CreateChecked(120))));

		return TReal.ExpM1(x) / x;
	}

	private static TReal Log1POverX(TReal x)
	{
		if (NumericUtils.LessThan(TReal.Abs(x), SeriesThreshold))
			return TReal.One - x * (Fractions<TReal>.Half - x * (Fractions<TReal>.Third - x * (Fractions<TReal>.Quarter - x / Numbers<TReal>.Five)));

		return TReal.LogP1(x) / x;
	}

	#endregion
}
