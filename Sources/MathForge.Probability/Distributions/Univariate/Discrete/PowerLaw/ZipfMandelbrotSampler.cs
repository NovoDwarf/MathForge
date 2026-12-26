using MathForge.Numerics.Exceptions;
using System.Numerics;
using MathForge.Random.Abstractions;
using MathForge.Sampling;

namespace MathForge.Distributions.Univariate.Discrete.PowerLaw;

/// <summary>Generates random samples from a finite power law on shifted positive ranks.</summary>
public sealed class ZipfMandelbrotSampler<TReal> where TReal : IFloatingPointIeee754<TReal>
{
	private readonly ZipfMandelbrotFunctions<TReal> _functions;

	/// <summary>Initializes the zipf mandelbrot sampler.</summary>
	public ZipfMandelbrotSampler(int n, TReal s, TReal q) : this(new ZipfMandelbrotFunctions<TReal>(n, s, q)) { }

	/// <summary>Initializes the zipf mandelbrot sampler.</summary>
	internal ZipfMandelbrotSampler(ZipfMandelbrotFunctions<TReal> functions)
	{
		_functions = functions;
	}

	/// <summary>The largest rank.</summary>
	public int N => _functions.N;

	/// <summary>The power law exponent.</summary>
	public TReal S => _functions.S;

	/// <summary>The shift applied to each rank.</summary>
	public TReal Q => _functions.Q;

	#region Sampling

	/// <summary>Draws a sample using the supplied random source.</summary>
	public int Sample(IRandom random) => Sample(random, _functions);

	/// <summary>Draws a sample using the supplied random source.</summary>
	internal static int Sample(IRandom random, ZipfMandelbrotFunctions<TReal> functions)
	{
		MathGuard.ThrowIfNull(random);
		return functions.N == 1 ? 1 : functions.Quantile(UniformSampler.NextOpenUnit<TReal>(random));
	}

	/// <summary>Draws a sample using the supplied random source.</summary>
	public TInteger Sample<TInteger>(IRandom random) where TInteger : IBinaryInteger<TInteger>
		=> TInteger.CreateChecked(Sample(random));

	/// <summary>Fills the destination with random samples.</summary>
	public void Fill<TInteger>(IRandom random, Span<TInteger> destination) where TInteger : IBinaryInteger<TInteger>
	{
		MathGuard.ThrowIfNull(random);

		for (var i = 0; i < destination.Length; i++)
			destination[i] = TInteger.CreateChecked(Sample(random));
	}

	#endregion
}
