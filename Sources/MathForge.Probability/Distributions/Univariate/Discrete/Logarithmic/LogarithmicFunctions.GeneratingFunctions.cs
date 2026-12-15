using System.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Distributions.Univariate.Discrete.Logarithmic;

public static partial class LogarithmicFunctions
{
	/// <summary>Calculates the probability generating function.</summary>
	[Pure]
	public static T ProbabilityGeneratingFunction<T>(T p, T z) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogProbabilityGeneratingFunction(p, z));

	/// <summary>
	/// Calculates the logarithmic probability generating function
	/// for arguments in the unit interval.
	/// </summary>
	[Pure]
	public static T LogProbabilityGeneratingFunction<T>(T p, T z) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(p);
		MathArgumentException.ThrowIfNegativeOrZero(p);
		MathArgumentException.ThrowIfGreaterThanOrEqual(p, T.One);
		MathArgumentException.ThrowIfNotProbability(z);

		if (T.IsZero(z))
			return T.NegativeInfinity;

		if (z == T.One)
			return T.Zero;

		return LogMomentGeneratingFunctionCore(p, T.Log(z));
	}

	/// <summary>Calculates the moment generating function.</summary>
	[Pure]
	public static T MomentGeneratingFunction<T>(T p, T t) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogMomentGeneratingFunction(p, t));

	/// <summary>Calculates the logarithmic moment generating function.</summary>
	[Pure]
	public static T LogMomentGeneratingFunction<T>(T p, T t) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(p);
		MathArgumentException.ThrowIfNegativeOrZero(p);
		MathArgumentException.ThrowIfGreaterThanOrEqual(p, T.One);
		
		return LogMomentGeneratingFunctionCore(p, t);
	}

	private static T LogMomentGeneratingFunctionCore<T>(T p, T t) where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(t))
			return T.NaN;

		if (T.IsZero(t))
			return T.Zero;

		var logP = T.Log(p);

		if (t >= -logP)
			return T.PositiveInfinity;

		var normalization = -T.LogP1(-p);
		var logArgument = logP + t;

		// Preserve the first-order variation near t = 0.
		if (T.Abs(t) <= Constants<T>.MgfThreshold)
		{
			var ratio = (p / (T.One - p)) * T.ExpM1(t);

			if (T.Abs(ratio) <= Fractions<T>.Half)
			{
				var delta = -T.LogP1(-ratio);
				return T.LogP1(delta / normalization);
			}
		}

		if (logArgument <= Constants<T>.LogMachineEpsilon)
			return logArgument - T.Log(normalization);

		var logComplement = LogMath.LogOneMinusExp(logArgument);

		return T.Log(-logComplement) - T.Log(normalization);
	}

	/// <summary>Calculates the cumulant generating function.</summary>
	[Pure]
	public static T CumulantGeneratingFunction<T>(T p, T t) where T : IFloatingPointIeee754<T>
		=> LogMomentGeneratingFunction(p, t);

	/// <summary>Calculates the Laplace transform.</summary>
	[Pure]
	public static T LaplaceTransform<T>(T p, T s) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogLaplaceTransform(p, s));

	/// <summary>Calculates the logarithmic Laplace transform.</summary>
	[Pure]
	public static T LogLaplaceTransform<T>(T p, T s) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNegative(s);
		return LogMomentGeneratingFunction(p, -s);
	}
}
