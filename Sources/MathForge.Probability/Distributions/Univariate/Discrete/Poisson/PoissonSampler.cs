using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Sampling;

namespace MathForge.Distributions.Univariate.Discrete.Poisson;

/// <summary>Generates random samples from a Poisson count with the specified expected value.</summary>
public static class PoissonSampler<TReal> where TReal : IFloatingPointIeee754<TReal>
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static TInteger Sample<TInteger>(IRandom random, TReal lambda) where TInteger : IBinaryInteger<TInteger>
	{
		MathGuard.ThrowIfNull(random);

		MathGuard.ThrowIfNotFinite(lambda);
		MathGuard.ThrowIfNegative(lambda);

		if (NumericUtils.AreEqual(lambda, TReal.Zero))
			return TInteger.Zero;

		MathGuard.ThrowIfGreaterThan(lambda, Floats<TReal>.MaxSafeInteger, MathGuardExceptionKind.Arithmetic, null, "Lambda exceeds the sampler's numerical range.");

		var result = NumericUtils.LessThan(lambda, Numbers<TReal>.Ten)
			? SampleKnuth(random, lambda)
			: SamplePtrs(random, lambda);

		return TInteger.CreateChecked(result);
	}

	private static TReal SampleKnuth(IRandom random, TReal lambda)
	{
		var limit = TReal.Exp(-lambda);
		var product = TReal.One;
		var k = 0;

		do
		{
			k++;

			product *= UniformSampler.NextOpenUnit<TReal>(random);
		}
		while (NumericUtils.GreaterThan(product, limit));

		return TReal.CreateChecked(k - 1);
	}

	private static TReal SamplePtrs(IRandom random, TReal lambda)
	{
		var sqrtLambda = TReal.Sqrt(lambda);
		var logLambda = TReal.Log(lambda);

		var b = Ptrs.BIntercept + Ptrs.BSlope * sqrtLambda;
		var a = -Ptrs.AOffset + Ptrs.ASlope * b;

		var inverseAlpha = Ptrs.AlphaIntercept + Ptrs.AlphaNumerator / (b - Ptrs.AlphaShift);
		var vr = Ptrs.SqueezeIntercept - Ptrs.SqueezeNumerator / (b - Numbers<TReal>.Two);

		while (true)
		{
			var u = UniformSampler.NextOpenUnit<TReal>(random) - Fractions<TReal>.Half;
			var v = UniformSampler.NextOpenUnit<TReal>(random);
			var us = Fractions<TReal>.Half - TReal.Abs(u);
			var k = TReal.Floor((Numbers<TReal>.Two * a / us + b) * u + lambda + Ptrs.CenterOffset);

			if (NumericUtils.LessThan(k, TReal.Zero))
				continue;

			if (NumericUtils.GreaterThanOrEqual(us, Ptrs.AcceptanceWidth) && NumericUtils.LessThanOrEqual(v, vr))
				return k;

			if (NumericUtils.LessThan(us, Ptrs.RejectionWidth) && NumericUtils.GreaterThan(v, us))
				continue;

			var left = TReal.Log(v) + TReal.Log(inverseAlpha) - TReal.Log(a / (us * us) + b);
			var right = PoissonFunctions.LogProbabilityMass(k, lambda);

			if (NumericUtils.LessThanOrEqual(left, right))
				return k;
		}
	}

	// Coefficients of the transformed rejection method for large means.
	private static class Ptrs
	{
		public static readonly TReal BIntercept = TReal.CreateChecked(0.931);
		public static readonly TReal BSlope = TReal.CreateChecked(2.53);
		public static readonly TReal AOffset = TReal.CreateChecked(0.059);
		public static readonly TReal ASlope = TReal.CreateChecked(0.02483);
		public static readonly TReal AlphaIntercept = TReal.CreateChecked(1.1239);
		public static readonly TReal AlphaNumerator = TReal.CreateChecked(1.1328);
		public static readonly TReal AlphaShift = TReal.CreateChecked(3.4);
		public static readonly TReal SqueezeIntercept = TReal.CreateChecked(0.9277);
		public static readonly TReal SqueezeNumerator = TReal.CreateChecked(3.6224);
		public static readonly TReal CenterOffset = TReal.CreateChecked(0.43);
		public static readonly TReal AcceptanceWidth = TReal.CreateChecked(0.07);
		public static readonly TReal RejectionWidth = TReal.CreateChecked(0.013);
	}
}
