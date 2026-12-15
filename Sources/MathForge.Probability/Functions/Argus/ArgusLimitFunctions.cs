using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerical.Functions.Special.Beta;
using MathForge.Numerical.Integration;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Integers;

namespace MathForge.Functions.Argus;

/// <summary>
/// Provides moment functions for the limiting Argus distribution.
/// </summary>
public static class ArgusLimitFunctions
{
	private const int IntegrationSteps = 2048;
	
	/// <summary>
	/// Gets the standard deviation of the normalized distribution.
	/// </summary>
	[Pure]
	public static T StandardDeviation<T>() where T : IFloatingPointIeee754<T> 
		=> Constants<T>.StandardDeviation;

	/// <summary>
	/// Gets the moments of the normalized distribution.
	/// </summary>
	[Pure]
	public static UnivariateMoments<T> Moments<T>() where T : IFloatingPointIeee754<T>
		=> Constants<T>.Moments;
	
	/// <summary>
	/// Calculates a raw moment of the scaled distribution.
	/// </summary>
	[Pure]
	public static T RawMoment<T>(T scale, int order) where T : IFloatingPointIeee754<T>
	{
		ValidateScale(scale);
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		return order switch
		{
			0 => T.One,
			1 => scale * Constants<T>.M1,
			_ => T.Exp(LogNormalizedRawMoment<T>(order) + T.CreateChecked(order) * T.Log(scale))
		};
	}

	/// <summary>
	/// Calculates a raw moment of the normalized distribution.
	/// </summary>
	[Pure]
	public static T NormalizedRawMoment<T>(int order)
		where T : IFloatingPointIeee754<T>
	{
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		return order switch
		{
			0 => T.One,
			1 => Constants<T>.M1,
			2 => Constants<T>.M2,
			3 => Constants<T>.M3,
			4 => Constants<T>.M4,
			_ => T.Exp(LogNormalizedRawMoment<T>(order))
		};
	}

	/// <summary>
	/// Calculates the logarithm of a normalized raw moment.
	/// </summary>
	[Pure]
	public static T LogNormalizedRawMoment<T>(int order) where T : IFloatingPointIeee754<T>
	{
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		if (order == 0)
			return T.Zero;

		return LogBetaRatioFunction.Calculate(
			T.One,
			Constants<T>.Beta,
			T.CreateChecked(order) * Fractions<T>.Half);
	}
	
	/// <summary>
	/// Calculates a central moment of the scaled distribution.
	/// </summary>
	[Pure]
	public static T CentralMoment<T>(T scale, int order)
		where T : IFloatingPointIeee754<T>
	{
		ValidateScale(scale);
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		return order switch
		{
			0 => T.One,
			1 => T.Zero,
			2 => MomentMath.ScaleVariance(Constants<T>.Mu2, scale),
			_ => MomentMath.LogScaleCentralMoment(NormalizedCentralMoment<T>(order), T.Log(scale), order)
		};
	}

	/// <summary>
	/// Calculates a central moment of the normalized distribution.
	/// </summary>
	[Pure]
	public static T NormalizedCentralMoment<T>(int order) where T : IFloatingPointIeee754<T>
	{
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		return order switch
		{
			0 => T.One,
			1 => T.Zero,
			2 => Constants<T>.Mu2,
			3 => Constants<T>.Mu3,
			4 => Constants<T>.Mu4,
			_ => Expectation<T>(y => IntegerPower.Calculate(y - Constants<T>.M1, order))
		};
	}
	
	/// <summary>
	/// Calculates a standardized moment of the distribution.
	/// </summary>
	[Pure]
	public static T StandardizedMoment<T>(int order) where T : IFloatingPointIeee754<T>
	{
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		return order switch
		{
			0 => T.One,
			1 => T.Zero,
			2 => T.One,
			3 => Constants<T>.Moments.Skewness,
			4 => Constants<T>.Moments.Kurtosis,
			_ => Expectation<T>(y => IntegerPower.Calculate(MomentMath.Standardize(y, Constants<T>.M1, Constants<T>.StandardDeviation), order))
		};
	}
	
	private static T Expectation<T>(Func<T, T> function) where T : IFloatingPointIeee754<T>
	{
		return SimpsonIntegrator.Integrate(
			theta =>
			{
				var (sin, cos) = T.SinCos(theta);
				return Numbers<T>.Three * sin * cos * cos * function(sin);
			},
			T.Zero,
			T.Pi * Fractions<T>.Half,
			IntegrationSteps);
	}

	private static void ValidateScale<T>(T scale) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(scale);
		MathArgumentException.ThrowIfNegativeOrZero(scale);
	}
	
	/// <summary>
	/// Contains type-specific analytical moments of the
	/// normalized limiting Argus distribution.
	/// </summary>
	private static class Constants<T> where T : IFloatingPointIeee754<T>
	{
		/// <summary>The beta shape parameter (3/2).</summary>
		public static readonly T Beta =
			T.One + Fractions<T>.Half;

		#region Raw Moments

		/// <summary>The first raw moment (3π/16).</summary>
		public static readonly T M1 = Numbers<T>.Three * T.Pi / T.CreateChecked(16);

		/// <summary>The second raw moment (2/5).</summary>
		public static readonly T M2 = Numbers<T>.Two / Numbers<T>.Five;

		/// <summary>The third raw moment (3π/32).</summary>
		public static readonly T M3 = M1 * Fractions<T>.Half;

		/// <summary>The fourth raw moment (8/35).</summary>
		public static readonly T M4 = Numbers<T>.Eight / T.CreateChecked(35);

		#endregion

		#region Central Moments

		/// <summary>The second central moment.</summary>
		public static readonly T Mu2 = MomentMath.VarianceFromRawMoments(M1, M2);

		/// <summary>The third central moment.</summary>
		public static readonly T Mu3 = MomentMath.ThirdCentralMoment(M1, M2, M3);

		/// <summary>The fourth central moment.</summary>
		public static readonly T Mu4 = MomentMath.FourthCentralMoment(M1, M2, M3, M4);

		#endregion

		#region Characteristics

		/// <summary>The standard deviation.</summary>
		public static readonly T StandardDeviation = T.Sqrt(Mu2);

		/// <summary>The univariate moment characteristics.</summary>
		public static readonly UnivariateMoments<T> Moments = new(
			M1,
			Mu2,
			MomentMath.Skewness(Mu3, Mu2),
			MomentMath.ExcessKurtosis(Mu4, Mu2));

		#endregion
	}
}