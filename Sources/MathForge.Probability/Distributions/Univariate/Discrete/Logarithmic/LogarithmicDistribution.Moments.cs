using MathForge.Numerics.Exceptions;
using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Distributions.Univariate.Discrete.Logarithmic;

public sealed partial class LogarithmicDistribution<TInteger, TReal>
	where TInteger : IBinaryInteger<TInteger>
	where TReal : IFloatingPointIeee754<TReal>
{
	#region Raw Moments

	/// <summary>Calculates a raw moment.</summary>
	[Pure]
	public TReal RawMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		return order switch
		{
			0 => TReal.One,
			1 => Mean,
			_ => LogarithmicFunctions.RawMoment(P, order)
		};
	}

	/// <summary>Calculates a logarithmic raw moment.</summary>
	[Pure]
	public TReal LogRawMoment(int order)
		=> LogarithmicFunctions.LogRawMoment(P, order);

	#endregion

	#region Central Moments

	/// <summary>Calculates a central moment.</summary>
	[Pure]
	public TReal CentralMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		return order switch
		{
			0 => TReal.One,
			1 => TReal.Zero,
			2 => Variance,
			3 => MomentMath.CentralMoment(Skewness, StandardDeviation, order),
			4 => MomentMath.CentralMoment(Kurtosis, StandardDeviation, order),
			_ => LogarithmicFunctions.CentralMoment(P, order)
		};
	}

	/// <summary>
	/// Calculates a central moment in signed logarithmic representation.
	/// </summary>
	[Pure]
	public SignedLog<TReal> SignedLogCentralMoment(int order)
		=> LogarithmicFunctions.SignedLogCentralMoment(P, order);

	/// <summary>
	/// Calculates the logarithm of the absolute central moment.
	/// </summary>
	[Pure]
	public TReal LogAbsoluteCentralMoment(int order)
		=> SignedLogCentralMoment(order).LogMagnitude;

	#endregion

	/// <summary>Calculates a standardized moment.</summary>
	[Pure]
	public TReal StandardizedMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		return order switch
		{
			0 => TReal.One,
			1 => TReal.Zero,
			2 => TReal.One,
			3 => Skewness,
			4 => Kurtosis,
			_ => LogarithmicFunctions.StandardizedMoment(P, order)
		};
	}

	#region Factorial Moments

	/// <summary>Calculates a falling factorial moment.</summary>
	[Pure]
	public TReal FactorialMoment(int order)
		=> LogarithmicFunctions.FactorialMoment(P, order);

	/// <summary>Calculates a logarithmic falling factorial moment.</summary>
	[Pure]
	public TReal LogFactorialMoment(int order)
		=> LogarithmicFunctions.LogFactorialMoment(P, order);

	#endregion

	#region Cumulants

	/// <summary>Calculates a cumulant.</summary>
	[Pure]
	public TReal Cumulant(int order)
	{
		MathArgumentException.ThrowIfNegativeOrZero(order);

		return order switch
		{
			1 => Mean,
			2 => Variance,
			3 => CentralMoment(order),
			4 => MomentMath.CentralMoment(ExcessKurtosis, StandardDeviation, order),
			_ => LogarithmicFunctions.Cumulant(P, order)
		};
	}

	/// <summary>Calculates a cumulant of the standardized variable.</summary>
	[Pure]
	public TReal StandardizedCumulant(int order)
	{
		MathArgumentException.ThrowIfNegativeOrZero(order);

		return order switch
		{
			1 => TReal.Zero,
			2 => TReal.One,
			3 => Skewness,
			4 => ExcessKurtosis,
			_ => LogarithmicFunctions.StandardizedCumulant(P, order)
		};
	}

	#endregion

	#region Generating Functions

	/// <summary>Calculates the probability generating function.</summary>
	[Pure]
	public TReal ProbabilityGeneratingFunction(TReal z)
		=> LogarithmicFunctions.ProbabilityGeneratingFunction(P, z);

	/// <summary>Calculates the logarithmic probability generating function.</summary>
	[Pure]
	public TReal LogProbabilityGeneratingFunction(TReal z)
		=> LogarithmicFunctions.LogProbabilityGeneratingFunction(P, z);

	/// <summary>Calculates the moment generating function.</summary>
	[Pure]
	public TReal MomentGeneratingFunction(TReal t)
		=> LogarithmicFunctions.MomentGeneratingFunction(P, t);

	/// <summary>Calculates the logarithmic moment generating function.</summary>
	[Pure]
	public TReal LogMomentGeneratingFunction(TReal t)
		=> LogarithmicFunctions.LogMomentGeneratingFunction(P, t);

	/// <summary>Calculates the cumulant generating function.</summary>
	[Pure]
	public TReal CumulantGeneratingFunction(TReal t)
		=> LogMomentGeneratingFunction(t);

	/// <summary>Calculates the Laplace transform.</summary>
	[Pure]
	public TReal LaplaceTransform(TReal s)
		=> LogarithmicFunctions.LaplaceTransform(P, s);

	/// <summary>Calculates the logarithmic Laplace transform.</summary>
	[Pure]
	public TReal LogLaplaceTransform(TReal s)
		=> LogarithmicFunctions.LogLaplaceTransform(P, s);

	#endregion
}
