using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Distributions.Univariate.Continuous.StudentT;

public sealed partial class StudentTFunctions<T> where T : IFloatingPointIeee754<T>
{
	#region Moments

	private UnivariateMoments<T> CalculateMoments()
	{
		var mean = HasFiniteMean
			? Location
			: T.NaN;

		var variance = T.Exp(Numbers<T>.Two * _logStandardDeviation);
		var skewness = HasFiniteSkewness ? T.Zero : T.NaN;
		var excessKurtosis = HasFiniteKurtosis
			? Numbers<T>.Six / (DegreesOfFreedom - Numbers<T>.Four)
			: HasFiniteVariance ? T.PositiveInfinity : T.NaN;

		return new UnivariateMoments<T>(mean, variance, skewness, excessKurtosis);
	}

	private T CalculateLogStandardDeviation()
	{
		if (!HasFiniteMean)
			return T.NaN;

		if (!HasFiniteVariance)
			return T.PositiveInfinity;

		return _logScale + Fractions<T>.Half * T.LogP1(Numbers<T>.Two / (DegreesOfFreedom - Numbers<T>.Two));
	}

	#endregion

	/// <summary>Calculates the moment about zero of the specified order.</summary>
	[Pure]
	public T RawMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);

		if (order == 0)
			return T.One;

		if (NumericUtils.LessThanOrEqual(DegreesOfFreedom, T.CreateChecked(order)))
		{
			return (order & 1) == 0
				? T.PositiveInfinity
				: T.NaN;
		}

		if (order == 1)
			return Location;

		if (NumericUtils.AreEqual(Location, T.Zero))
			return CentralMoment(order);

		var logLocation = T.Log(T.Abs(Location));

		var logCoefficient = T.Zero;
		var logCentralMoment = T.Zero;
		var logResult = T.NegativeInfinity;

		// E[X^r] = sum C(r, k) * location^(r-k) * centralMoment(k).
		// Only even central moments contribute.
		for (long k = 0; k <= order; k += 2)
		{
			var power = order - k;
			var logLocationPower = power == 0
				? T.Zero
				: T.CreateChecked(power) * logLocation;

			logResult = LogMath.LogAddExp(logResult, logCoefficient + logLocationPower + logCentralMoment);

			if (k + 2 > order)
				break;

			logCoefficient += T.Log(T.CreateChecked(order - k))
			                  + T.Log(T.CreateChecked(order - k) - T.One)
			                  - T.Log(T.CreateChecked(k) + T.One)
			                  - T.Log(T.CreateChecked(k) + Numbers<T>.Two);

			logCentralMoment += T.Log(T.CreateChecked(k) + T.One)
			                    + Numbers<T>.Two * _logScale
			                    - T.LogP1(-(T.CreateChecked(k) + Numbers<T>.Two) / DegreesOfFreedom);
		}

		var magnitude = T.Exp(logResult);

		return NumericUtils.LessThan(Location, T.Zero) && (order & 1) != 0
			? -magnitude
			: magnitude;
	}

	#region Central Moments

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

		if (NumericUtils.LessThanOrEqual(DegreesOfFreedom, T.CreateChecked(order)))
		{
			return (order & 1) == 0
				? T.PositiveInfinity
				: T.NaN;
		}

		if ((order & 1) != 0)
			return T.Zero;

		if (order == 2)
			return Moments.Variance;

		return T.Exp(EvaluateLogCentralMoment(order));
	}

	private T EvaluateLogCentralMoment(int order)
	{
		var result = T.CreateChecked(order) * _logScale;

		for (long k = 2; k <= order; k += 2)
			result += T.Log(T.CreateChecked(k) - T.One) - T.LogP1(T.CreateChecked(-k) / DegreesOfFreedom);
		
		return result;
	}

	#endregion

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

		if (NumericUtils.LessThanOrEqual(DegreesOfFreedom, T.CreateChecked(order)))
		{
			return (order & 1) == 0
				? T.PositiveInfinity
				: T.NaN;
		}

		switch (order)
		{
			case 1: return T.Zero;
			case 2: return T.One;
			case 3: return T.Zero;
			case 4: return Moments.Kurtosis;
		}

		if ((order & 1) != 0)
			return T.Zero;

		return T.Exp(EvaluateLogStandardizedMoment(order));
	}

	private T EvaluateLogStandardizedMoment(int order)
	{
		var result = T.Zero;

		for (long k = 4; k <= order; k += 2)
			result += T.Log(T.CreateChecked(k) - T.One) + T.LogP1((T.CreateChecked(k) - Numbers<T>.Two) / (DegreesOfFreedom - T.CreateChecked(k)));
		
		return result;
	}

	#endregion

	/// <summary>Calculates the cumulant of the specified order.</summary>
	[Pure]
	public T Cumulant(int order)
	{
		MathGuard.ThrowIfNegativeOrZero(order);

		if (NumericUtils.LessThanOrEqual(DegreesOfFreedom, T.CreateChecked(order)))
			return T.NaN;

		switch (order)
		{
			case 1: return Location;
			case 2: return Moments.Variance;
		}

		if ((order & 1) != 0)
			return T.Zero;

		if (order == 4)
			return T.Exp(T.Log(Numbers<T>.Six) - T.Log(DegreesOfFreedom - Numbers<T>.Four) + Numbers<T>.Four * _logStandardDeviation);
		
		var halfOrder = order / 2;

		var moments = new T[checked(halfOrder + 1)];
		var cumulants = new T[moments.Length];

		moments[0] = T.One;
		moments[1] = T.One;

		cumulants[1] = T.One;

		// Calculate only even cumulants in standardized space.
		for (var r = 2; r <= halfOrder; r++)
		{
			var degree = Numbers<T>.Two * T.CreateChecked(r);

			moments[r] = moments[r - 1] * (degree - T.One) * ((DegreesOfFreedom - Numbers<T>.Two) / (DegreesOfFreedom - degree));

			var result = moments[r];
			var coefficient = degree - T.One;

			for (var k = 1; k < r; k++)
			{
				result -= coefficient * cumulants[k] * moments[r - k];

				var index = Numbers<T>.Two * T.CreateChecked(k);

				coefficient *= (degree - index) * (degree - index - T.One) / (index * (index + T.One));
			}

			cumulants[r] = result;
		}

		var cumulant = cumulants[halfOrder];

		if (NumericUtils.AreEqual(cumulant, T.Zero))
			return T.Zero;

		var logMagnitude = T.Log(T.Abs(cumulant)) + T.CreateChecked(order) * _logStandardDeviation;

		return T.CopySign(T.Exp(logMagnitude), cumulant);
	}
}
