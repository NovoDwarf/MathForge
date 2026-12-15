using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerical.Combinatorics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Continuous.Normal;

public static partial class StandardNormalFunctions
{
	/// <summary>Returns the univariate moment characteristics.</summary>
	[Pure]
	public static UnivariateMoments<T> CalculateMoments<T>() where T : IFloatingPointIeee754<T>
		=> Constants<T>.Moments;

	#region Raw Moments

	/// <summary>Calculates a raw moment.</summary>
	[Pure]
	public static T RawMoment<T>(int order) where T : IFloatingPointIeee754<T>
		=> CentralMoment<T>(order);

	/// <summary>Calculates a logarithmic raw moment.</summary>
	[Pure]
	public static T LogRawMoment<T>(int order) where T : IFloatingPointIeee754<T>
		=> LogCentralMoment<T>(order);

	#endregion

	#region Central Moments

	/// <summary>Calculates a central moment.</summary>
	[Pure]
	public static T CentralMoment<T>(int order) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNegative(order);

		if ((order & 1) != 0)
			return T.Zero;

		return order switch
		{
			0 or 2 => T.One,
			4 => Numbers<T>.Three,
			6 => Numbers<T>.Fifteen,
			_ => T.Exp(LogCentralMoment<T>(order))
		};
	}

	/// <summary>Calculates a logarithmic central moment.</summary>
	[Pure]
	public static T LogCentralMoment<T>(int order) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNegative(order);

		if ((order & 1) != 0)
			return T.NegativeInfinity;

		return order switch
		{
			0 or 2 => T.Zero,
			4 => Logs<T>.NaturalThree,
			_ => LogDoubleFactorialFunction.Calculate<T>(order - 1)
		};
	}

	#endregion

	#region Standardized Moments

	/// <summary>Calculates a standardized moment.</summary>
	[Pure]
	public static T StandardizedMoment<T>(int order) where T : IFloatingPointIeee754<T>
		=> CentralMoment<T>(order);

	/// <summary>Calculates a logarithmic standardized moment.</summary>
	[Pure]
	public static T LogStandardizedMoment<T>(int order) where T : IFloatingPointIeee754<T>
		=> LogCentralMoment<T>(order);

	#endregion

	/// <summary>Calculates a cumulant.</summary>
	[Pure]
	public static T Cumulant<T>(int order) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNegativeOrZero(order);
		return order == 2 ? T.One : T.Zero;
	}

	#region Generating Functions

	/// <summary>Calculates the moment generating function.</summary>
	[Pure]
	public static T MomentGeneratingFunction<T>(T t) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogMomentGeneratingFunction(t));

	/// <summary>Calculates the logarithmic moment generating function.</summary>
	[Pure]
	public static T LogMomentGeneratingFunction<T>(T t) where T : IFloatingPointIeee754<T>
		=> (Fractions<T>.Half * t) * t;

	/// <summary>Calculates the cumulant generating function.</summary>
	[Pure]
	public static T CumulantGeneratingFunction<T>(T t) where T : IFloatingPointIeee754<T>
		=> LogMomentGeneratingFunction(t);

	#endregion
}
