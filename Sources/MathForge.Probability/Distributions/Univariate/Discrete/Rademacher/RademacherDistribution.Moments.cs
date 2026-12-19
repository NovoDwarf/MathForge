using System.Numerics;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Distributions.Univariate.Discrete.Rademacher;

public sealed partial class RademacherDistribution<TInteger, TReal>
	where TInteger : IBinaryInteger<TInteger>, ISignedNumber<TInteger>
	where TReal : IFloatingPointIeee754<TReal>
{
	#region Raw Moments

	/// <summary>Calculates a raw moment.</summary>
	[Pure]
	public TReal RawMoment(int order)
		=> _functions.RawMoment(order);

	/// <summary>Calculates a raw moment in signed logarithmic representation.</summary>
	[Pure]
	public SignedLog<TReal> SignedLogRawMoment(int order)
		=> _functions.LogRawMoment(order);

	/// <summary>Calculates the logarithm of the absolute raw moment.</summary>
	[Pure]
	public TReal LogAbsoluteRawMoment(int order)
		=> SignedLogRawMoment(order).LogMagnitude;

	#endregion

	#region Central Moments

	/// <summary>Calculates a central moment.</summary>
	[Pure]
	public TReal CentralMoment(int order)
		=> _functions.CentralMoment(order);

	/// <summary>Calculates a central moment in signed logarithmic representation.</summary>
	[Pure]
	public SignedLog<TReal> SignedLogCentralMoment(int order)
		=> _functions.LogCentralMoment(order);

	/// <summary>Calculates the logarithm of the absolute central moment.</summary>
	[Pure]
	public TReal LogAbsoluteCentralMoment(int order)
		=> SignedLogCentralMoment(order).LogMagnitude;

	#endregion

	#region Standardized Moments

	/// <summary>Calculates a standardized moment.</summary>
	[Pure]
	public TReal StandardizedMoment(int order)
		=> _functions.StandardizedMoment(order);

	/// <summary>
	/// Calculates a standardized moment in signed logarithmic representation.
	/// </summary>
	[Pure]
	public SignedLog<TReal> SignedLogStandardizedMoment(int order)
		=> _functions.LogStandardizedMoment(order);

	/// <summary>
	/// Calculates the logarithm of the absolute standardized moment.
	/// </summary>
	[Pure]
	public TReal LogAbsoluteStandardizedMoment(int order)
		=> SignedLogStandardizedMoment(order).LogMagnitude;

	#endregion

	#region Cumulants

	/// <summary>Calculates a cumulant.</summary>
	[Pure]
	public TReal Cumulant(int order)
		=> _functions.Cumulant(order);

	/// <summary>Calculates a cumulant in signed logarithmic representation.</summary>
	[Pure]
	public SignedLog<TReal> SignedLogCumulant(int order)
		=> _functions.LogCumulant(order);

	/// <summary>Calculates the logarithm of the absolute cumulant.</summary>
	[Pure]
	public TReal LogAbsoluteCumulant(int order)
		=> SignedLogCumulant(order).LogMagnitude;

	/// <summary>Calculates a cumulant of the standardized variable.</summary>
	[Pure]
	public TReal StandardizedCumulant(int order)
		=> _functions.StandardizedCumulant(order);

	#endregion

	#region Generating Functions

	/// <summary>Calculates the moment generating function.</summary>
	[Pure]
	public TReal MomentGeneratingFunction(TReal t)
		=> _functions.MomentGeneratingFunction(t);

	/// <summary>Calculates the logarithmic moment generating function.</summary>
	[Pure]
	public TReal LogMomentGeneratingFunction(TReal t)
		=> _functions.LogMomentGeneratingFunction(t);

	/// <summary>Calculates the cumulant generating function.</summary>
	[Pure]
	public TReal CumulantGeneratingFunction(TReal t)
		=> _functions.CumulantGeneratingFunction(t);

	/// <summary>Calculates the Laplace transform.</summary>
	[Pure]
	public TReal LaplaceTransform(TReal s)
		=> _functions.LaplaceTransform(s);

	/// <summary>Calculates the logarithmic Laplace transform.</summary>
	[Pure]
	public TReal LogLaplaceTransform(TReal s)
		=> _functions.LogLaplaceTransform(s);

	#endregion
}
