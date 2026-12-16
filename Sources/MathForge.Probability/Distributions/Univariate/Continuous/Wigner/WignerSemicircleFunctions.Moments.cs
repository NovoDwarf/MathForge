using System.Numerics;
using MathForge.Numerical.SpecialFunctions.Gamma;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Distributions.Univariate.Continuous.Wigner;

public sealed partial class WignerSemicircleFunctions<T>
	where T : IFloatingPointIeee754<T>
{
	private static T CalculateLogCatalan(int n)
	{
		switch (n)
		{
			case 0:
			case 1:
				return T.Zero;

			case 2:
				return LogTwo;
		}

		if (n <= 64)
		{
			// C_n = C_(n-1) * (4n - 2) / (n + 1).

			var result = T.One;

			for (var k = 2; k <= n; k++)
			{
				result *=
					(Numbers<T>.Four * T.CreateChecked(k) - Numbers<T>.Two) / (T.CreateChecked(k) + T.One);
			}

			return T.Log(result);
		}

		return LogGammaFunction.Calculate(Numbers<T>.Two * T.CreateChecked(n) + T.One)
			   - LogGammaFunction.Calculate(T.CreateChecked(n) + T.One)
			   - LogGammaFunction.Calculate(T.CreateChecked(n) + Numbers<T>.Two);
	}

	#region Raw Moments

	/// <summary>Calculates the moment about zero of the specified order.</summary>
	[Pure]
	public T RawMoment(int order)
	{
		return CentralMoment(order);
	}

	/// <summary>Calculates the natural logarithm of the raw moment.</summary>
	[Pure]
	public T LogRawMoment(int order)
	{
		return LogCentralMoment(order);
	}

	#endregion

	#region Central Moments

	/// <summary>Calculates the moment about the mean of the specified order.</summary>
	[Pure]
	public T CentralMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		switch (order)
		{
			case 0: return T.One;
			case 1: return T.Zero;
			case 2: return Moments.Variance;
		}

		if ((order & 1) != 0)
			return T.Zero;

		return T.Exp(LogCentralMoment(order));
	}

	/// <summary>Calculates the natural logarithm of the central moment.</summary>
	[Pure]
	public T LogCentralMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		if (order == 0)
			return T.Zero;

		if ((order & 1) != 0)
			return T.NegativeInfinity;

		// E[X^(2n)] = C_n * (R / 2)^(2n),
		// where C_n is the n-th Catalan number.

		return CalculateLogCatalan(order / 2)
			   + T.CreateChecked(order) * _logStandardDeviation;
	}

	#endregion

	#region Standardized Moments

	/// <summary>Calculates the moment of the centered and standardized variable.</summary>
	[Pure]
	public T StandardizedMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		switch (order)
		{
			case 0: return T.One;
			case 1: return T.Zero;
			case 2: return T.One;
			case 3: return T.Zero;
			case 4: return Numbers<T>.Two;
		}

		if ((order & 1) != 0)
			return T.Zero;

		// Standardized even moments are exactly
		// the corresponding Catalan numbers.

		return T.Exp(
			CalculateLogCatalan(order / 2));
	}

	/// <summary>Calculates the natural logarithm of the standardized moment.</summary>
	[Pure]
	public T LogStandardizedMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		if ((order & 1) != 0)
			return T.NegativeInfinity;

		return CalculateLogCatalan(order / 2);
	}

	#endregion

	#region Cumulants

	/// <summary>Calculates the cumulant of the specified order.</summary>
	[Pure]
	public T Cumulant(int order)
	{
		MathArgumentException.ThrowIfNegativeOrZero(order);

		switch (order)
		{
			case 1: return T.Zero;
			case 2: return Moments.Variance;
		}

		if ((order & 1) != 0)
			return T.Zero;

		var n = order / 2;

		// For the standardized semicircle distribution:
		//
		// kappa_2  = 1
		// kappa_4  = -1
		// kappa_6  = 5
		// kappa_8  = -56
		// kappa_10 = 1092
		//
		// Use the positive Rayleigh-sum recurrence
		// instead of subtracting raw moments.

		var logMagnitude =
			CalculateLogStandardizedCumulantMagnitude(n);

		var magnitude = T.Exp(
			logMagnitude
			+ T.CreateChecked(order) * _logStandardDeviation);

		return (n & 1) == 0
			? -magnitude
			: magnitude;
	}

	private static T
		CalculateLogStandardizedCumulantMagnitude(int n)
	{
		switch (n)
		{
			case 1:
			case 2:
				return T.Zero;

			case 3:
				return T.Log(Numbers<T>.Five);

			case 4:
				return T.Log(T.CreateChecked(56));

			case 5:
				return T.Log(T.CreateChecked(1092));
		}

		// Rayleigh sums over positive zeros of J_1:
		//
		// S_1 = 1/8,
		//
		// S_n = sum(S_k * S_(n-k)) / (n + 1).
		//
		// The standardized cumulants satisfy:
		//
		// |kappa_(2n)| = (2n)! * 4^n * S_n / n.

		var sums = new T[checked(n + 1)];

		sums[1] = -Numbers<T>.Three * LogTwo;

		for (var r = 2; r <= n; r++)
		{
			var result = T.NegativeInfinity;

			for (var k = 1; k < r; k++)
			{
				result = LogMath.LogAddExp(
					result,
					sums[k] + sums[r - k]);
			}

			sums[r] =
				result - T.Log(T.CreateChecked(r) + T.One);
		}

		return LogGammaFunction.Calculate(Numbers<T>.Two * T.CreateChecked(n) + T.One)
			   + Numbers<T>.Two * T.CreateChecked(n) * LogTwo
			   + sums[n]
			   - T.Log(T.CreateChecked(n));
	}

	#endregion
}
