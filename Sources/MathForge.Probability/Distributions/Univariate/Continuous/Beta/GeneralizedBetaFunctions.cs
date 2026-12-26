using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerical.SpecialFunctions.Beta;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Continuous.Beta;

/// <summary>
/// Provides numerical functions for the standard generalized
/// beta distribution of the first kind.
/// </summary>
public static class GeneralizedBetaFunctions
{
	/// <summary>
	/// Calculates the first four moment characteristics.
	/// </summary>
	[Pure]
	public static UnivariateMoments<T> CalculateMoments<T>(T alpha, T beta, T p) where T : IFloatingPointIeee754<T>
	{
		ValidateParameters(alpha, beta, p);

		if (NumericUtils.AreEqual(p, T.One))
			return new BetaFunctions<T>(alpha, beta).Moments;

		if (NumericUtils.AreEqual(alpha * p, T.One) && NumericUtils.AreEqual(beta, T.One))
			return Constants<T>.UniformMoments;

		return MomentMath.FromLogRawMoments(
			LogRawMomentCore(alpha, beta, p, 1),
			LogRawMomentCore(alpha, beta, p, 2),
			LogRawMomentCore(alpha, beta, p, 3),
			LogRawMomentCore(alpha, beta, p, 4));
	}

	#region Raw Moments

	/// <summary>
	/// Calculates a raw moment of the distribution.
	/// </summary>
	[Pure]
	public static T RawMoment<T>(T alpha, T beta, T p, int order) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogRawMoment(alpha, beta, p, order));

	/// <summary>
	/// Calculates the natural logarithm of a raw moment.
	/// </summary>
	[Pure]
	public static T LogRawMoment<T>(T alpha, T beta, T p, int order) where T : IFloatingPointIeee754<T>
	{
		ValidateParameters(alpha, beta, p);

		MathGuard.ThrowIfNegative(order);

		return LogRawMomentCore(alpha, beta, p, order);
	}

	/// <summary>Calculates the natural logarithm of the raw moment core.</summary>
	[Pure]
	internal static T LogRawMomentCore<T>(T alpha, T beta, T p, int order) where T : IFloatingPointIeee754<T>
	{
		if (order == 0)
			return T.Zero;

		var shift = T.CreateChecked(order) / p;

		return T.Min(T.Zero, LogBetaRatioFunction.Calculate(alpha, beta, shift));
	}

	#endregion

	private static void ValidateParameters<T>(T alpha, T beta, T p) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNotFinite(alpha);
		MathGuard.ThrowIfNotFinite(beta);
		MathGuard.ThrowIfNotFinite(p);

		MathGuard.ThrowIfNegativeOrZero(alpha);
		MathGuard.ThrowIfNegativeOrZero(beta);
		MathGuard.ThrowIfNegativeOrZero(p);
	}

	private static class Constants<T> where T : IFloatingPointIeee754<T>
	{
		public static readonly UnivariateMoments<T> UniformMoments = new(Fractions<T>.Half, T.One / Numbers<T>.Twelve, T.Zero, -Numbers<T>.Six / Numbers<T>.Five);
	}
}
