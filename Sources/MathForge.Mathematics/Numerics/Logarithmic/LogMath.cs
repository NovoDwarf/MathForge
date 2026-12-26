using System.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Summation;

namespace MathForge.Numerics.Logarithmic;

/// <summary>Evaluates sums, differences and ratios in logarithmic form to reduce cancellation and overflow.</summary>
public static class LogMath
{
	/// <summary>Computes the natural logarithm of the sum of two exponentials.</summary>
	/// <typeparam name="T">Numeric type of the components.</typeparam>
	public static T LogAddExp<T>(T a, T b) where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(a) || T.IsNaN(b))
			return T.NaN;

		if (T.IsPositiveInfinity(a) || T.IsPositiveInfinity(b))
			return T.PositiveInfinity;

		if (T.IsNegativeInfinity(a))
			return b;

		if (T.IsNegativeInfinity(b))
			return a;

		var maximum = T.Max(a, b);
		var minimum = T.Min(a, b);

		return maximum + LogOnePlus(T.Exp(minimum - maximum));
	}

	/// <summary>Computes the natural logarithm of one minus the exponential of the input.</summary>
	/// <typeparam name="T">Numeric type of the components.</typeparam>
	public static T LogOneMinusExp<T>(T x) where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(x) || NumericUtils.GreaterThan(x, T.Zero))
			return T.NaN;

		if (NumericUtils.AreEqual(x, T.Zero))
			return T.NegativeInfinity;

		if (T.IsNegativeInfinity(x))
			return T.Zero;

		var threshold = Logs<T>.NegativeNaturalTwo;

		return NumericUtils.LessThan(x, threshold)
			? LogOnePlus(-T.Exp(x))
			: T.Log(-ExpMinusOne(x));
	}

	/// <summary>Computes the logarithm of the difference of two exponentials, in argument order.</summary>
	/// <typeparam name="T">Numeric type of the components.</typeparam>
	public static T LogSubtractExp<T>(T a, T b) where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(a) || T.IsNaN(b) || NumericUtils.GreaterThan(b, a))
			return T.NaN;

		if (T.IsPositiveInfinity(a) && T.IsPositiveInfinity(b))
			return T.NaN;

		if (NumericUtils.AreEqual(a, b))
			return T.NegativeInfinity;

		if (T.IsNegativeInfinity(b))
			return a;

		return a + LogOneMinusExp(b - a);
	}

	/// <summary>
	/// Calculates the logarithm of the sum of exponentials
	/// using maximum shifting for numerical stability.
	/// </summary>
	public static T LogSumExp<T>(ReadOnlySpan<T> values) where T : IFloatingPointIeee754<T>
	{
		var maximum = T.NegativeInfinity;

		foreach (var value in values)
		{
			if (T.IsNaN(value))
				return T.NaN;

			maximum = T.Max(maximum, value);
		}

		if (T.IsInfinity(maximum))
			return maximum;

		// Half and Single cannot accumulate long sequences reliably in their own precision.
		if (typeof(T) == typeof(Half) || typeof(T) == typeof(float))
		{
			var maxDouble = double.CreateChecked(maximum);
			var wideSum = new CompensatedSum<double>();
			var skipped = false;
			
			foreach (var value in values)
			{
				if (!skipped && NumericUtils.AreEqual(value, maximum))
				{
					skipped = true;
					continue;
				}

				wideSum.Add(Math.Exp(double.CreateChecked(value) - maxDouble));
			}
			return T.CreateChecked(maxDouble + LogOnePlus(wideSum.Value));
		}

		// Sum the tail separately so a dominant term of exp(0) cannot hide it.
		var sum = new CompensatedSum<T>();
		var skippedMaximum = false;
		
		foreach (var value in values)
		{
			if (!skippedMaximum && NumericUtils.AreEqual(value, maximum))
			{
				skippedMaximum = true;
				continue;
			}

			sum.Add(T.Exp(value - maximum));
		}

		return maximum + LogOnePlus(sum.Value);
	}
	
	/// <summary>
	/// Calculates log(1 + x) - x while avoiding cancellation
	/// for arguments close to zero.
	/// </summary>
	[Pure]
	public static T LogP1MinusX<T>(T x) where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(x) || NumericUtils.LessThan(x, -T.One))
			return T.NaN;

		if (NumericUtils.AreEqual(x, -T.One) || T.IsPositiveInfinity(x))
			return T.NegativeInfinity;

		if (T.IsZero(x))
			return T.Zero;

		if (NumericUtils.GreaterThanOrEqual(T.Abs(x), Constants<T>.SeriesThreshold))
			return LogOnePlus(x) - x;

		var term = -x * x * Fractions<T>.Half;
		var sum = term;

		for (var i = 3; i <= Constants<T>.MaxSeriesIterations; i++)
		{
			var n = T.CreateChecked(i);

			term *= -x * ((n - T.One) / n);
			sum += term;

			if (NumericUtils.LessThanOrEqual(T.Abs(term), T.Abs(sum) * Constants<T>.Tolerance))
				break;
		}

		return sum;
	}
	
	/// <summary>
	/// Calculates log(exp(x) - 1) without intermediate overflow.
	/// </summary>
	[Pure]
	public static T LogExpM1<T>(T x) where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(x) || NumericUtils.LessThan(x, T.Zero))
			return T.NaN;

		if (T.IsZero(x))
			return T.NegativeInfinity;

		if (NumericUtils.LessThanOrEqual(x, Logs<T>.NaturalTwo))
			return T.Log(ExpMinusOne(x));

		return x + LogOnePlus(-T.Exp(-x));
	}
	
	/// <summary>
	/// Calculates log(log(1 + exp(x))) without unnecessary
	/// overflow or underflow.
	/// </summary>
	[Pure]
	public static T LogLogP1Exp<T>(T x) where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (T.IsInfinity(x))
			return x;

		if (NumericUtils.LessThanOrEqual(x, T.Log(Floats<T>.MachineEpsilon)))
			return x;

		return T.Log(Softplus(x));
	}
	
	/// <summary>Computes the natural logarithm of the ratio of the two inputs.</summary>
	/// <typeparam name="T">Numeric type of the components.</typeparam>
	public static T LogRatio<T>(T numerator, T denominator) where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(numerator) || T.IsNaN(denominator) || NumericUtils.LessThan(numerator, T.Zero) || NumericUtils.LessThanOrEqual(denominator, T.Zero))
			return T.NaN;

		if (T.IsPositiveInfinity(numerator) && T.IsPositiveInfinity(denominator))
			return T.NaN;

		if (NumericUtils.AreEqual(numerator, denominator))
			return T.Zero;

		if (NumericUtils.AreEqual(numerator, T.Zero) || T.IsPositiveInfinity(denominator))
			return T.NegativeInfinity;

		var difference = numerator - denominator;

		if (NumericUtils.LessThanOrEqual(T.Abs(difference), denominator / T.CreateChecked(2)))
			return LogOnePlus(difference / denominator);

		return T.Log(numerator) - T.Log(denominator);
	}
	
	/// <summary>Computes the natural logarithm of one plus the exponential of the input.</summary>
	/// <typeparam name="T">Numeric type of the components.</typeparam>
	public static T Softplus<T>(T x) where T : IFloatingPointIeee754<T>
	{
		if (NumericUtils.GreaterThan(x, T.Zero))
			return x + LogOnePlus(T.Exp(-x));

		return LogOnePlus(T.Exp(x));
	}
	
	/// <summary>
	/// Scales a value by the exponential of a logarithmic factor
	/// while preserving its sign.
	/// </summary>
	public static T Scale<T>(T value, T logScale) where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(value) || T.IsNaN(logScale))
			return T.NaN;

		if (NumericUtils.AreEqual(value, T.Zero))
			return T.IsPositiveInfinity(logScale) ? T.NaN : value;

		if (NumericUtils.AreEqual(logScale, T.Zero))
			return value;

		var factor = T.Exp(logScale);
		if (T.IsNormal(factor))
			return value * factor;

		var magnitude = T.Exp(T.Log(T.Abs(value)) + logScale);

		return T.CopySign(magnitude, value);
	}
	
	// Recover the low bits lost in 1 + x. Some runtime implementations of LogP1
	// are equivalent to Log(1 + x) and discard tiny arguments entirely.
	internal static T LogOnePlus<T>(T x) where T : IFloatingPointIeee754<T>
	{
		var rounded = T.One + x;
		
		if (NumericUtils.AreEqual(rounded, T.One))
			return x;
		
		if (NumericUtils.LessThanOrEqual(rounded, T.Zero) || !T.IsFinite(rounded))
			return T.Log(rounded);
		
		return T.Log(rounded) * (x / (rounded - T.One));
	}
	
	internal static T ExpMinusOne<T>(T x) where T : IFloatingPointIeee754<T>
	{
		var exp = T.Exp(x);
		var difference = exp - T.One;
		if (NumericUtils.GreaterThanOrEqual(T.Abs(x), Fractions<T>.Half) || !T.IsFinite(x))
			return difference;
		if (NumericUtils.AreEqual(difference, T.Zero))
			return x;
		return difference * (x / T.Log(exp));
	}

	private static class Constants<T> where T : IFloatingPointIeee754<T>
	{
		/// <summary>The threshold for using the power series expansion.</summary>
		public static readonly T SeriesThreshold = T.CreateChecked(0.01);

		/// <summary>The relative convergence tolerance.</summary>
		public static readonly T Tolerance = Floats<T>.MachineEpsilon;

		/// <summary>The maximum number of power series terms.</summary>
		public const int MaxSeriesIterations = 20;
	}
}
