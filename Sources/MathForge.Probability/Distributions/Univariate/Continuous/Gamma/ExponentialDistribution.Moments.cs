using System.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Continuous.Gamma;

public sealed partial class ExponentialDistribution<T>
	where T : IFloatingPointIeee754<T>
{
	#region Raw Moments

	/// <inheritdoc />
	[Pure]
	public T RawMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		return order switch
		{
			0 => T.One,
			1 => Mean,
			_ => T.Exp(LogRawMoment(order))
		};
	}

	/// <summary>Calculates the logarithm of a raw moment.</summary>
	[Pure]
	public T LogRawMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		if (order == 0)
			return T.Zero;

		return T.FusedMultiplyAdd(-T.CreateChecked(order), _logRate, StandardExponentialFunctions.LogRawMoment<T>(order));
	}

	#endregion

	#region Central Moments

	/// <inheritdoc />
	[Pure]
	public T CentralMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		return order switch
		{
			0 => T.One,
			1 => T.Zero,
			2 => Variance,
			_ => T.Exp(LogCentralMoment(order))
		};
	}

	/// <summary>Calculates the logarithm of a central moment.</summary>
	[Pure]
	public T LogCentralMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		return order switch
		{
			0 => T.Zero,
			1 => T.NegativeInfinity,
			_ => T.FusedMultiplyAdd(-T.CreateChecked(order), _logRate, StandardExponentialFunctions.LogCentralMoment<T>(order))
		};
	}

	#endregion

	/// <inheritdoc />
	[Pure]
	public T StandardizedMoment(int order)
		=> StandardExponentialFunctions.StandardizedMoment<T>(order);

	#region Cumulants

	/// <inheritdoc />
	[Pure]
	public T Cumulant(int order)
	{
		MathArgumentException.ThrowIfNegativeOrZero(order);

		return order switch
		{
			1 => Mean,
			2 => Variance,
			_ => T.Exp(LogCumulant(order))
		};
	}

	/// <summary>Calculates the logarithm of a cumulant.</summary>
	[Pure]
	public T LogCumulant(int order)
	{
		MathArgumentException.ThrowIfNegativeOrZero(order);

		return T.FusedMultiplyAdd(-T.CreateChecked(order), _logRate, StandardExponentialFunctions.LogCumulant<T>(order));
	}

	#endregion

	#region Generating Functions

	/// <inheritdoc />
	[Pure]
	public T MomentGeneratingFunction(T t)
		=> T.Exp(LogMomentGeneratingFunction(t));

	/// <inheritdoc />
	[Pure]
	public T LogMomentGeneratingFunction(T t)
		=> StandardExponentialFunctions.LogMomentGeneratingFunction(Rate, t);

	/// <summary>Calculates the cumulant generating function.</summary>
	[Pure]
	public T CumulantGeneratingFunction(T t)
		=> LogMomentGeneratingFunction(t);

	/// <summary>Calculates the Laplace transform.</summary>
	[Pure]
	public T LaplaceTransform(T s)
		=> T.Exp(LogLaplaceTransform(s));

	/// <summary>Calculates the logarithmic Laplace transform.</summary>
	[Pure]
	public T LogLaplaceTransform(T s)
	{
		MathArgumentException.ThrowIfNegative(s);

		return LogMomentGeneratingFunction(-s);
	}

	#endregion
}
