using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Distributions.Univariate.Continuous.Triangular;

public sealed partial class TriangularFunctions<T> where T : IFloatingPointIeee754<T>
{
	#region Moments

	private UnivariateMoments<T> CalculateMoments()
	{
		var denominator = T.One - ModeProbability * ComplementaryModeProbability;

		var mean = T.Lerp(Minimum, Maximum, _meanFraction);
		var variance = T.Exp(Numbers<T>.Two * _logStandardDeviation);
		var skewness =
			SqrtTwo
			* (ComplementaryModeProbability - ModeProbability)
			* (T.One + ModeProbability)
			* (T.One + ComplementaryModeProbability)
			/ (Numbers<T>.Five * denominator * T.Sqrt(denominator));

		return new(mean, variance, skewness, -T.CreateChecked(0.6));
	}

	private static T EvaluateMoment(int order, T a, T b, T c)
	{
		var first = T.One;
		var second = T.One;
		var third = T.One;

		// Complete homogeneous symmetric polynomials.
		for (long r = 1; r <= order; r++)
		{
			first *= a;
			second = T.FusedMultiplyAdd(b, second, first);
			third = T.FusedMultiplyAdd(c, third, second);
		}

		return third * (Numbers<T>.Two / (T.CreateChecked(order) + T.One) / (T.CreateChecked(order) + Numbers<T>.Two));
	}

	private static T ScaleMoment(T moment, T logScale)
	{
		if (NumericUtils.AreEqual(moment, T.Zero))
			return moment;

		return T.CopySign(T.Exp(T.Log(T.Abs(moment)) + logScale), moment);
	}

	#endregion

	/// <summary>Calculates the moment about zero of the specified order.</summary>
	[Pure]
	public T RawMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);

		switch (order)
		{
			case 0: return T.One;
			case 1: return Mean;
		}

		if (IsSymmetric && NumericUtils.AreEqual(Mean, T.Zero) && (order & 1) != 0)
			return T.Zero;

		var scale = T.Max(T.Abs(Minimum), T.Abs(Maximum));
		var moment = EvaluateMoment(order, Minimum / scale, Maximum / scale, Mode / scale);

		return ScaleMoment(moment, T.CreateChecked(order) * T.Log(scale));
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

		if (IsSymmetric && (order & 1) != 0)
			return T.Zero;

		var moment = EvaluateMoment(order, -_meanFraction, T.One - _meanFraction, ModeProbability - _meanFraction);

		return ScaleMoment(moment, T.CreateChecked(order) * _logWidth);
	}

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
			case 3: return Moments.Skewness;
			case 4: return Moments.Kurtosis;
		}

		if (IsSymmetric && (order & 1) != 0)
			return T.Zero;

		var moment = EvaluateMoment(order, -_meanFraction, T.One - _meanFraction, ModeProbability - _meanFraction);

		return ScaleMoment(moment, T.CreateChecked(-order) * T.Log(_standardDeviationFactor));
	}

	/// <summary>Calculates the cumulant of the specified order.</summary>
	[Pure]
	public T Cumulant(int order)
	{
		MathGuard.ThrowIfNegativeOrZero(order);

		switch (order)
		{
			case 1: return Mean;
			case 2: return Moments.Variance;
			case 3: return CentralMoment(3);
			case 4: return ScaleMoment(Moments.ExcessKurtosis, Numbers<T>.Four * _logStandardDeviation);
		}

		if (IsSymmetric && (order & 1) != 0)
			return T.Zero;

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

			if (IsSymmetric && (index & 1) != 0)
				continue;

			var result = moments[index];
			var coefficient = T.One;

			for (var k = 1; k < index; k++)
			{
				result -= coefficient * cumulants[k] * moments[index - k];
				coefficient *= T.CreateChecked(r - k) / T.CreateChecked(k);
			}

			cumulants[index] = result;
		}

		return ScaleMoment(cumulants[order], T.CreateChecked(order) * _logStandardDeviation);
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

		if (T.IsPositiveInfinity(t))
			return NumericUtils.GreaterThan(Maximum, T.Zero) ? T.PositiveInfinity : T.NegativeInfinity;

		if (T.IsNegativeInfinity(t))
			return NumericUtils.LessThan(Minimum, T.Zero) ? T.PositiveInfinity : T.NegativeInfinity;

		var absolute = T.Abs(t);

		var logSpan = T.Log(absolute) + _logWidth;
		var span = T.Exp(logSpan);

		// Taylor expansion of the cumulant generating function.
		if (NumericUtils.LessThan(span, T.CreateChecked(1e-3)))
		{
			var scaledDeviation = span * _standardDeviationFactor;
			var squared = scaledDeviation * scaledDeviation;
			var third = T.CopySign(scaledDeviation, t) * squared;

			return t * Mean
				   + squared * Fractions<T>.Half
				   + Moments.Skewness * third / Numbers<T>.Six
				   + Moments.ExcessKurtosis * squared * squared / T.CreateChecked(24);
		}

		// Reflect the distribution when t is negative.
		var endpoint = NumericUtils.GreaterThan(t, T.Zero) ? Maximum : Minimum;

		var logNearWidth = NumericUtils.GreaterThan(t, T.Zero) ? _logRightWidth : _logLeftWidth;
		var logFarWidth = NumericUtils.GreaterThan(t, T.Zero) ? _logLeftWidth : _logRightWidth;

		var logNear = T.Log(absolute) + logNearWidth;
		var logFar = T.Log(absolute) + logFarWidth;

		var near = T.Exp(logNear);
		var far = T.Exp(logFar);

		// Conditional integrals on the two linear segments.
		var logNearWeight = logNearWidth - _logWidth;
		var logFarWeight = logFarWidth - _logWidth;

		var left = logNearWeight + LogIncreasingBetaLaplace(near, logNear);
		var right = logFarWeight - near + LogDecreasingBetaLaplace(far, logFar);

		return t * endpoint + LogMath.LogAddExp(left, right);
	}

	// Laplace transform of Beta(2, 1).
	private static T LogIncreasingBetaLaplace(T x, T logX)
	{
		switch (x)
		{
			case var _ when NumericUtils.AreEqual(x, T.Zero): return T.Zero;
			case var _ when NumericUtils.LessThan(x, Fractions<T>.Half): return LogBetaLaplaceSeries(x, true);
			case var _ when NumericUtils.GreaterThan(x, T.CreateChecked(50)): return LogTwo - Numbers<T>.Two * logX;
			default:
			{
				var numerator = -T.ExpM1(-x) - x * T.Exp(-x);
				return LogTwo + T.Log(numerator) - Numbers<T>.Two * logX;
			}
		}
	}

	// Laplace transform of Beta(1, 2).
	private static T LogDecreasingBetaLaplace(T x, T logX)
	{
		if (NumericUtils.AreEqual(x, T.Zero))
			return T.Zero;

		if (NumericUtils.LessThan(x, Fractions<T>.Half))
			return LogBetaLaplaceSeries(x, false);

		if (T.IsPositiveInfinity(x))
			return LogTwo - logX;

		var numerator = x + T.ExpM1(-x);

		return LogTwo + T.Log(numerator) - Numbers<T>.Two * logX;
	}

	private static T LogBetaLaplaceSeries(T x, bool increasing)
	{
		var sum = T.Zero;
		var term = T.One;

		for (var k = 1; k <= 64; k++)
		{
			term *= -x / T.CreateChecked(k);

			var moment = increasing
				? Numbers<T>.Two / (T.CreateChecked(k) + Numbers<T>.Two)
				: Numbers<T>.Two / (T.CreateChecked(k) + T.One) / (T.CreateChecked(k) + Numbers<T>.Two);

			var next = sum + term * moment;

			if (NumericUtils.AreEqual(next, sum))
				break;

			sum = next;
		}

		return T.LogP1(sum);
	}

	#endregion
}
