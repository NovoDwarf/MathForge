using System.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.IdealSoliton;

/// <summary>Generates random samples from the ideal soliton degree distribution.</summary>
public static class IdealSolitonSampler
{
	private const long MaximumSupportedK = 9_007_199_254_740_991L;
	
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static TInteger Sample<TInteger>(IRandom random, TInteger k) where TInteger : IBinaryInteger<TInteger> => TInteger.CreateChecked(Sample(random, long.CreateChecked(k)));

	/// <summary>Draws a sample using the supplied random source.</summary>
	public static long Sample(IRandom random, long k)
	{
		ArgumentNullException.ThrowIfNull(random);

		MathArgumentException.ThrowIfNegativeOrZero(k);
		MathArgumentException.ThrowIfGreaterThan(k, MaximumSupportedK);
		if (k == 1)
			return 1;

		return IdealSolitonFunctions.Quantile(random.NextDouble(), k);
	}

	/// <summary>Fills the destination with random samples.</summary>
	public static void Fill<TInteger>(IRandom random, TInteger k, Span<TInteger> destination)
		where TInteger : IBinaryInteger<TInteger>
	{
		ArgumentNullException.ThrowIfNull(random);

		var size = long.CreateChecked(k);

		MathArgumentException.ThrowIfNegativeOrZero(k);
		MathArgumentException.ThrowIfGreaterThan(double.CreateChecked(k), MaximumSupportedK);
		
		if (size == 1)
		{
			destination.Fill(TInteger.One);
			return;
		}

		for (var i = 0; i < destination.Length; i++)
			destination[i] = TInteger.CreateChecked(IdealSolitonFunctions.Quantile(random.NextDouble(), size));
	}
}
