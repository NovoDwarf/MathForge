using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Integers;

namespace MathForge.Distributions.Univariate.Continuous.Uniform;

public sealed partial class IrwinHallFunctions<T>
	where T : IFloatingPointIeee754<T>
{
	#region Moments

	private T CalculateSymmetricSumMoment(int order, T scale)
		=> CalculateSymmetricSumMoments(order, scale)[order];

	private T[] CalculateSymmetricSumMoments(int order, T scale)
	{
		var moments = new T[checked(order + 1)];
		var component = new T[moments.Length];

		moments[0] = T.One;
		component[0] = T.One;

		var squared = scale * scale;
		var power = T.One;

		// Moments of Uniform(-scale, scale).
		for (long k = 2; k <= order; k += 2)
		{
			power *= squared;
			component[(int)k] = power / (T.CreateChecked(k) + T.One);
		}

		// Convolution of independent symmetric variables.
		for (var i = 0; i < N; i++)
		{
			for (var r = order - (order & 1); r >= 2; r -= 2)
			{
				var result = moments[r];
				var coefficient = T.One;

				for (long k = 2; k <= r; k += 2)
				{
					coefficient *= (T.CreateChecked(r - k) + Numbers<T>.Two) * (T.CreateChecked(r - k) + T.One) / (T.CreateChecked(k) * (T.CreateChecked(k) - T.One));

					result += coefficient * moments[r - (int)k] * component[(int)k];
				}

				moments[r] = result;
			}
		}

		return moments;
	}

	#endregion

	#region Raw Moments

	/// <summary>Calculates the scaled raw moment.</summary>
	[Pure]
	internal T ScaledRawMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);

		var moments = CalculateNormalizedCentralMoments(order);

		var result = T.Zero;
		var logCoefficient = T.CreateChecked(-order) * Logs<T>.NaturalTwo;

		for (long k = 0; k <= order; k++)
		{
			if ((k & 1) == 0)
			{
				var moment = moments[(int)k];

				if (NumericUtils.GreaterThan(moment, T.Zero))
					result += T.Exp(logCoefficient + T.Log(moment));
			}

			if (k < order)
				logCoefficient += T.Log(T.CreateChecked(order) - T.CreateChecked(k)) - T.Log(T.CreateChecked(k) + T.One);
		}

		return T.Clamp(result, T.Zero, T.One);
	}

	/// <summary>Calculates the moment about zero of the specified order.</summary>
	[Pure]
	public T RawMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);

		switch (order)
		{
			case 0: return T.One;
			case 1: return Mean;
			case 2: return Moments.Variance + Mean * Mean;
		}

		if (IsUniform)
			return T.One / (T.CreateChecked(order) + T.One);

		var moments = CalculateNormalizedCentralMoments(order);
		var result = T.Zero;
		var coefficient = T.One;

		// E[(X / Mean)^r] = E[(1 + Y)^r],
		// where Y = (X - Mean) / Mean.
		for (var k = 0; k <= order; k++)
		{
			if ((k & 1) == 0)
				result += coefficient * moments[k];

			coefficient *= (T.CreateChecked(order) - T.CreateChecked(k)) / (T.CreateChecked(k) + T.One);
		}

		return result * IntegerPower.Calculate(Mean, order);
	}

	#endregion

	#region Central Moments

	/// <summary>Calculates the scaled central moment.</summary>
	[Pure]
	internal T ScaledCentralMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);

		if (order == 0)
			return T.One;

		if ((order & 1) != 0)
			return T.Zero;

		return CalculateSymmetricSumMoment(order, Fractions<T>.Half / _n);
	}

	/// <summary>Calculates the moment about the mean of the specified order.</summary>
	[Pure]
	public T CentralMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);

		switch (order)
		{
			case 0: return T.One;
			case 1: return T.Zero;
			case 2: return Moments.Variance;
		}

		if ((order & 1) != 0)
			return T.Zero;

		return StandardizedMoment(order)
			   * IntegerPower.Calculate(StandardDeviation, order);
	}

	private T[] CalculateNormalizedCentralMoments(int order)
		=> CalculateSymmetricSumMoments(order, T.One / _n);

	#endregion

	/// <summary>Calculates the moment of the centered and standardized variable.</summary>
	[Pure]
	public T StandardizedMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);

		switch (order)
		{
			case 0: return T.One;
			case 1: return T.Zero;
			case 2: return T.One;
			case 3: return T.Zero;
			case 4: return Moments.Kurtosis;
		}

		if ((order & 1) != 0)
			return T.Zero;

		var scale = T.Sqrt(Numbers<T>.Three / _n);

		return CalculateSymmetricSumMoment(order, scale);
	}

	/// <summary>Calculates the cumulant of the specified order.</summary>
	[Pure]
	public T Cumulant(int order)
	{
		MathGuard.ThrowIfNegativeOrZero(order);
		return _n * UniformCumulants<T>.Calculate(order);
	}

	#region Generating Functions

	/// <summary>Evaluates the expectation of exp(tX).</summary>
	[Pure]
	public T MomentGeneratingFunction(T t) 
		=> T.Exp(LogMomentGeneratingFunction(t));

	/// <summary>Calculates the natural logarithm of the moment generating function.</summary>
	[Pure]
	public T LogMomentGeneratingFunction(T t)
	{
		if (T.IsNaN(t))
			return T.NaN;

		if (NumericUtils.AreEqual(t, T.Zero))
			return T.Zero;

		if (T.IsInfinity(t))
			return t;

		var absolute = T.Abs(t);

		// Taylor expansion around zero.
		if (NumericUtils.LessThan(absolute, Fractions<T>.Eighth))
		{
			var squared = t * t;

			var correction = squared *
				(T.One / T.CreateChecked(24) + squared *
				(-T.One / T.CreateChecked(2880) + squared *
				(T.One / T.CreateChecked(181440) + squared *
				(-T.One / T.CreateChecked(9676800)))));

			return _n * (t * Fractions<T>.Half + correction);
		}

		if (NumericUtils.GreaterThan(t, T.Zero))
			return _n * (t + T.LogP1(-T.Exp(-t)) - T.Log(t));
		
		return _n * (T.Log(-T.ExpM1(t)) - T.Log(-t));
	}

	#endregion
}
