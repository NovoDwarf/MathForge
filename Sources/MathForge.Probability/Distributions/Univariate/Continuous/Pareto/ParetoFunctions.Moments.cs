using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Distributions.Univariate.Continuous.Pareto;

public sealed partial class ParetoFunctions<T> where T : IFloatingPointIeee754<T>
{
	#region Moments

	private UnivariateMoments<T> CalculateMoments()
	{
		return new UnivariateMoments<T>(
			CalculateMean(),
			T.Exp(Numbers<T>.Two * _logStandardDeviation),
			CalculateSkewness(),
			CalculateExcessKurtosis());
	}

	private T CalculateMean()
	{
		if (!HasFiniteMean)
			return T.PositiveInfinity;

		return Scale * (Shape / (Shape - T.One));
	}

	private T CalculateLogStandardDeviation()
	{
		if (!HasFiniteMean)
			return T.NaN;

		if (!HasFiniteVariance)
			return T.PositiveInfinity;

		return _logScale - T.Log(Shape - T.One) + Fractions<T>.Half * T.LogP1(Numbers<T>.Two / (Shape - Numbers<T>.Two));
	}

	private T CalculateSkewness()
	{
		if (!HasFiniteVariance)
			return T.NaN;

		if (!HasFiniteSkewness)
			return T.PositiveInfinity;

		return Numbers<T>.Two * (T.One + Numbers<T>.Four / (Shape - Numbers<T>.Three)) * T.Sqrt((Shape - Numbers<T>.Two) / Shape);
	}

	private T CalculateExcessKurtosis()
	{
		if (!HasFiniteVariance)
			return T.NaN;

		if (!HasFiniteKurtosis)
			return T.PositiveInfinity;

		var inverse = T.One / Shape;
		var inverseSquared = inverse * inverse;

		var numerator = T.One + inverse - Numbers<T>.Six * inverseSquared - Numbers<T>.Two * inverseSquared * inverse;
		var denominator = ((Shape - Numbers<T>.Three) / Shape) * ((Shape - Numbers<T>.Four) / Shape);

		return Numbers<T>.Six * numerator / denominator;
	}

	#endregion

	/// <summary>Calculates the moment about zero of the specified order.</summary>
	[Pure]
	public T RawMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);

		if (order == 0)
			return T.One;

		if (NumericUtils.LessThanOrEqual(Shape, T.CreateChecked(order)))
			return T.PositiveInfinity;

		if (order == 1)
			return Mean;

		var logMoment = T.CreateChecked(order) * _logScale + T.LogP1(T.CreateChecked(order) / (Shape - T.CreateChecked(order)));

		return T.Exp(logMoment);
	}

	/// <summary>Calculates the moment about the mean of the specified order.</summary>
	[Pure]
	public T CentralMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);

		if (order == 0)
			return T.One;

		if (!HasFiniteMean)
			return T.NaN;

		if (order == 1)
			return T.Zero;

		if (NumericUtils.LessThanOrEqual(Shape, T.CreateChecked(order)))
			return T.PositiveInfinity;

		if (order == 2)
			return Moments.Variance;

		var logMoment = EvaluateLogStandardizedMoment(order) + T.CreateChecked(order) * _logStandardDeviation;

		return T.Exp(logMoment);
	}

	#region Standardized Moments

	/// <summary>Calculates the moment of the centered and standardized variable.</summary>
	[Pure]
	public T StandardizedMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);

		if (order == 0)
			return T.One;

		if (!HasFiniteVariance)
			return T.NaN;

		return order switch
		{
			1 => T.Zero,
			2 => T.One,
			3 => Moments.Skewness,
			4 => Moments.Kurtosis,
			_ => NumericUtils.LessThanOrEqual(Shape, T.CreateChecked(order)) ? T.PositiveInfinity : T.Exp(EvaluateLogStandardizedMoment(order))
		};
	}

	private T EvaluateLogStandardizedMoment(int order)
	{
		switch (order)
		{
			case 0: return T.Zero;
			case 1: return T.NegativeInfinity;
			case 2: return T.Zero;
		}

		var logPrevious = T.NegativeInfinity;
		var logCurrent = T.Zero;

		var ratio = (Shape - Numbers<T>.Two) / Shape;

		var logA = Fractions<T>.Half * T.Log(ratio);
		var logB = T.Log(ratio);

		for (long r = 3; r <= order; r++)
		{
			var logFactor = T.Log(T.CreateChecked(r)) - T.Log((Shape - T.CreateChecked(r)) / Shape);
			var logNext = logFactor + LogMath.LogAddExp(logA + logCurrent, logB + logPrevious);

			logPrevious = logCurrent;
			logCurrent = logNext;
		}

		return logCurrent;
	}

	#endregion

	/// <summary>Calculates the cumulant of the specified order.</summary>
	[Pure]
	public T Cumulant(int order)
	{
		MathGuard.ThrowIfNegativeOrZero(order);

		if (order == 1)
			return Mean;

		if (!HasFiniteMean)
			return T.NaN;

		if (order == 2)
			return Moments.Variance;

		if (NumericUtils.LessThanOrEqual(Shape, T.CreateChecked(order)))
			return T.NaN;

		switch (order)
		{
			case 3: return CentralMoment(3);
			case 4: return T.Exp(T.Log(Moments.ExcessKurtosis) + Numbers<T>.Four * _logStandardDeviation);
		}

		// Calculate cumulants in standardized space.
		var moments = new T[checked(order + 1)];
		var cumulants = new T[moments.Length];

		moments[0] = T.One;
		moments[1] = T.Zero;
		moments[2] = T.One;

		cumulants[1] = T.Zero;
		cumulants[2] = T.One;

		for (long r = 3; r <= order; r++)
		{
			var index = (int)r;

			moments[index] = StandardizedMoment(index);

			var result = moments[index];
			var coefficient = T.One;

			for (var k = 1; k < index; k++)
			{
				result -= coefficient * cumulants[k] * moments[index - k];
				coefficient *= T.CreateChecked(r - k) / T.CreateChecked(k);
			}

			cumulants[index] = result;
		}

		var cumulant = cumulants[order];

		if (NumericUtils.AreEqual(cumulant, T.Zero))
			return T.Zero;

		var logMagnitude = T.Log(T.Abs(cumulant)) + T.CreateChecked(order) * _logStandardDeviation;

		return T.CopySign(T.Exp(logMagnitude), cumulant);
	}
}
