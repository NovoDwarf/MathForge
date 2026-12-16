using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Intervals;
using MathForge.Numerical.SpecialFunctions.Gamma;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Continuous.Uniform;

/// <summary>Evaluates probability functions for the sum of independent standard uniform variables.</summary>
public sealed partial class IrwinHallFunctions<T> where T : IFloatingPointIeee754<T>
{
	private const int QuantileIterations = 1100;
	private static readonly Interval<T> ProbabilityInterval = Interval.Closed(T.Zero, T.One);
	
	private readonly T _n;
	private readonly T _logGammaN;
	private readonly T _logGammaNPlusOne;

	/// <summary>Initializes the irwin hall functions.</summary>
	public IrwinHallFunctions(int n)
	{
		MathArgumentException.ThrowIfNegativeOrZero(n);

		N = n;
		_n = T.CreateChecked(n);

		_logGammaN = LogGammaFunction.Calculate(_n);
		_logGammaNPlusOne = LogGammaFunction.Calculate(_n + T.One);

		StandardDeviation = T.Sqrt(_n / Numbers<T>.Twelve);
		Moments = new(
			Mean: _n * Fractions<T>.Half,
			Variance: _n / Numbers<T>.Twelve,
			Skewness: T.Zero,
			ExcessKurtosis: -Numbers<T>.Six / (Numbers<T>.Five * _n));
	}

	/// <summary>The number of independent uniform terms.</summary>
	public int N { get; }

	/// <summary>Whether all supported values have the same density or mass.</summary>
	public bool IsUniform => N == 1;

	#region Characteristics

	/// <summary>The expected value.</summary>
	public T Mean => Moments.Mean;

	/// <summary>The square root of the variance.</summary>
	public T StandardDeviation { get; }

	/// <summary>The mean, variance, skewness and excess kurtosis.</summary>
	public UnivariateMoments<T> Moments { get; }

	#endregion
}
