using MathForge.Numerics.Exceptions;
using System.Numerics;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.IdealSoliton;

/// <summary>Generates random samples from the ideal soliton degree distribution.</summary>
public static class IdealSolitonSampler<TReal> where TReal : IFloatingPointIeee754<TReal>
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static TInteger Sample<TInteger>(IRandom random, TInteger k) where TInteger : IBinaryInteger<TInteger> => TInteger.CreateChecked(Sample(random, long.CreateChecked(k)));

	/// <summary>Draws a sample using the supplied random source.</summary>
	public static long Sample(IRandom random, long k)
	{
		MathGuard.ThrowIfNull(random);

		IdealSolitonFunctions<TReal>.ValidateK(k);
	
		if (k == 1)
			return 1;

		return IdealSolitonFunctions<TReal>.Quantile(random.NextFloatingPoint<TReal>(), k);
	}

	/// <summary>Fills the destination with random samples.</summary>
	public static void Fill<TInteger>(IRandom random, TInteger k, Span<TInteger> destination) where TInteger : IBinaryInteger<TInteger>
	{
		MathGuard.ThrowIfNull(random);

		var size = long.CreateChecked(k);

		IdealSolitonFunctions<TReal>.ValidateK(size);

		if (size == 1)
		{
			destination.Fill(TInteger.One);
			return;
		}

		for (var i = 0; i < destination.Length; i++)
			destination[i] = TInteger.CreateChecked(IdealSolitonFunctions<TReal>.Quantile(random.NextFloatingPoint<TReal>(), size));
	}
}
