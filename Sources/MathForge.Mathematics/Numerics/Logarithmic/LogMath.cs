using System.Numerics;
using MathForge.Numerics.Constants;

namespace MathForge.Numerics.Logarithmic;

public static class LogMath
{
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

		return maximum + T.LogP1(T.Exp(minimum - maximum));
	}

	public static T LogOneMinusExp<T>(T x) where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(x) || x > T.Zero)
			return T.NaN;

		if (x == T.Zero)
			return T.NegativeInfinity;

		if (T.IsNegativeInfinity(x))
			return T.Zero;

		var threshold = -Logs<T>.NegativeNaturalTwo;

		return x < threshold
			? T.LogP1(-T.Exp(x))
			: T.Log(-T.ExpM1(x));
	}

	public static T LogSubtractExp<T>(T a, T b) where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(a) || T.IsNaN(b) || b > a)
			return T.NaN;

		if (T.IsPositiveInfinity(a) && T.IsPositiveInfinity(b))
			return T.NaN;

		if (a == b)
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

		var sum = T.Zero;

		foreach (var value in values)
			sum += T.Exp(value - maximum);

		return maximum + T.Log(sum);
	}
	
	/// <summary>
	/// Calculates log(1 + x) - x while avoiding cancellation
	/// for arguments close to zero.
	/// </summary>
	[Pure]
	public static T LogP1MinusX<T>(T x) where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(x) || x < -T.One)
			return T.NaN;

		if (x == -T.One || T.IsPositiveInfinity(x))
			return T.NegativeInfinity;

		if (T.IsZero(x))
			return T.Zero;

		if (T.Abs(x) >= Constants<T>.SeriesThreshold)
			return T.LogP1(x) - x;

		var term = -x * x * Fractions<T>.Half;
		var sum = term;

		for (var i = 3; i <= Constants<T>.MaxSeriesIterations; i++)
		{
			var n = T.CreateChecked(i);

			term *= -x * ((n - T.One) / n);
			sum += term;

			if (T.Abs(term) <= T.Abs(sum) * Constants<T>.Tolerance)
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
		if (T.IsNaN(x) || x < T.Zero)
			return T.NaN;

		if (T.IsZero(x))
			return T.NegativeInfinity;

		if (x <= Logs<T>.NaturalTwo)
			return T.Log(T.ExpM1(x));

		return x + T.LogP1(-T.Exp(-x));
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

		if (x <= T.Log(Floats<T>.MachineEpsilon))
			return x;

		return T.Log(Softplus(x));
	}
	
	public static T LogRatio<T>(T numerator, T denominator) where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(numerator) || T.IsNaN(denominator) || numerator < T.Zero || denominator <= T.Zero)
			return T.NaN;

		if (T.IsPositiveInfinity(numerator) && T.IsPositiveInfinity(denominator))
			return T.NaN;

		if (numerator == denominator)
			return T.Zero;

		if (numerator == T.Zero)
			return T.NegativeInfinity;

		var difference = numerator - denominator;

		if (T.Abs(difference) <= denominator / T.CreateChecked(2))
			return T.LogP1(difference / denominator);

		return T.Log(numerator) - T.Log(denominator);
	}
	
	public static T Softplus<T>(T x) where T : IFloatingPointIeee754<T>
	{
		if (x > T.Zero)
			return x + T.LogP1(T.Exp(-x));

		return T.LogP1(T.Exp(x));
	}
	
	/// <summary>
	/// Scales a value by the exponential of a logarithmic factor
	/// while preserving its sign.
	/// </summary>
	public static T Scale<T>(T value, T logScale) where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(value) || T.IsNaN(logScale))
			return T.NaN;

		if (value == T.Zero)
			return T.IsPositiveInfinity(logScale) ? T.NaN : value;

		var magnitude = T.Exp(T.Log(T.Abs(value)) + logScale);

		return T.CopySign(magnitude, value);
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