using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Distributions.Univariate.Continuous.Normal;

public sealed partial class NormalDistribution<T> where T : IFloatingPointIeee754<T>
{
	#region Raw Moments

	/// <summary>Calculates a raw moment.</summary>
	[Pure]
	public T RawMoment(int order)
		=> NormalMomentFunctions.RawMoment(Mean, StandardDeviation, order);

	/// <summary>
	/// Calculates a raw moment in signed logarithmic representation.
	/// </summary>
	[Pure]
	public SignedLog<T> SignedLogRawMoment(int order)
		=> NormalMomentFunctions.SignedLogRawMoment(Mean, StandardDeviation, order);

	/// <summary>
	/// Calculates the logarithm of the absolute raw moment.
	/// </summary>
	[Pure]
	public T LogAbsoluteRawMoment(int order)
		=> NormalMomentFunctions.LogAbsoluteRawMoment(Mean, StandardDeviation, order);

	#endregion

	#region Central Moments

	/// <summary>Calculates a central moment.</summary>
	[Pure]
	public T CentralMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		return order switch
		{
			0 => T.One,
			2 => Variance,
			_ => (order & 1) != 0 ? T.Zero : T.Exp(LogCentralMoment(order))
		};
	}

	/// <summary>Calculates a logarithmic central moment.</summary>
	[Pure]
	public T LogCentralMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);
		return MomentMath.ScaleLogMoment(StandardNormalFunctions.LogCentralMoment<T>(order), _logStandardDeviation, order);
	}

	#endregion

	#region Standardized Moments

	/// <summary>Calculates a standardized moment.</summary>
	[Pure]
	public T StandardizedMoment(int order)
		=> StandardNormalFunctions.StandardizedMoment<T>(order);

	/// <summary>Calculates a logarithmic standardized moment.</summary>
	[Pure]
	public T LogStandardizedMoment(int order)
		=> StandardNormalFunctions.LogCentralMoment<T>(order);

	#endregion

	#region Cumulants

	/// <summary>Calculates a cumulant.</summary>
	[Pure]
	public T Cumulant(int order)
	{
		MathArgumentException.ThrowIfNegativeOrZero(order);

		return order switch
		{
			1 => Mean,
			2 => Variance,
			_ => T.Zero
		};
	}

	/// <summary>
	/// Calculates a cumulant in signed logarithmic representation.
	/// </summary>
	[Pure]
	public SignedLog<T> SignedLogCumulant(int order)
	{
		MathArgumentException.ThrowIfNegativeOrZero(order);

		return order switch
		{
			1 => SignedLog<T>.FromValue(Mean),
			2 => new SignedLog<T>(T.One, Numbers<T>.Two * _logStandardDeviation),
			_ => SignedLog<T>.Zero
		};
	}

	/// <summary>Calculates a cumulant of the standardized variable.</summary>
	[Pure]
	public T StandardizedCumulant(int order)
		=> StandardNormalFunctions.Cumulant<T>(order);

	#endregion

	#region Generating Functions

	/// <summary>Calculates the moment generating function.</summary>
	[Pure]
	public T MomentGeneratingFunction(T t)
		=> T.Exp(LogMomentGeneratingFunction(t));

	/// <summary>
	/// Calculates the logarithmic moment generating function.
	/// </summary>
	[Pure]
	public T LogMomentGeneratingFunction(T t)
		=> NormalMomentFunctions.LogMomentGeneratingFunction(Mean, StandardDeviation, t);

	/// <summary>Calculates the cumulant generating function.</summary>
	[Pure]
	public T CumulantGeneratingFunction(T t)
		=> LogMomentGeneratingFunction(t);

	#endregion
}
