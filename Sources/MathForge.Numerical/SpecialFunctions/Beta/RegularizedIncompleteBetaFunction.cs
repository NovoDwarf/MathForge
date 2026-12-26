using System.Numerics;
using MathForge.Numerical.Stability;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Numerical.SpecialFunctions.Beta;

/// <summary>
/// Evaluates the regularized incomplete beta function
/// using continued fractions.
/// </summary>
public static class RegularizedIncompleteBetaFunction
{
	private const int MaxIterations = 10000;
	
	/// <summary>
	/// Calculates the regularized incomplete beta function.
	/// </summary>
	public static T Calculate<T>(T x, T a, T b) where T : IFloatingPointIeee754<T> 
		=> T.Exp(LogCalculate(x, a, b));

	/// <summary>
	/// Calculates the complement of the regularized
	/// incomplete beta function.
	/// </summary>
	public static T Complement<T>(T x, T a, T b) where T : IFloatingPointIeee754<T> 
		=> T.Exp(LogComplement(x, a, b));

	/// <summary>
	/// Calculates the natural logarithm of the regularized
	/// incomplete beta function.
	/// </summary>
	public static T LogCalculate<T>(T x, T a, T b) where T : IFloatingPointIeee754<T>
	{
		if (!IsValid(x, a, b))
			return T.NaN;

		if (NumericUtils.AreEqual(x, T.Zero))
			return T.NegativeInfinity;

		if (NumericUtils.AreEqual(x, T.One))
			return T.Zero;

		var threshold = Threshold(a, b);

		if (NumericUtils.LessThan(x, threshold))
			return LogTail(x, a, b, T.Log(x), T.LogP1(-x));

		var complement = LogTail(T.One - x, b, a, T.LogP1(-x), T.Log(x));

		return LogMath.LogOneMinusExp(complement);
	}

	/// <summary>
	/// Calculates the natural logarithm of the complement
	/// of the regularized incomplete beta function.
	/// </summary>
	public static T LogComplement<T>(T x, T a, T b) where T : IFloatingPointIeee754<T>
	{
		if (!IsValid(x, a, b))
			return T.NaN;

		if (NumericUtils.AreEqual(x, T.Zero))
			return T.Zero;

		if (NumericUtils.AreEqual(x, T.One))
			return T.NegativeInfinity;

		var threshold = Threshold(a, b);

		if (NumericUtils.GreaterThanOrEqual(x, threshold))
			return LogTail(T.One - x, b, a, T.LogP1(-x), T.Log(x));

		return LogMath.LogOneMinusExp(LogTail(x, a, b, T.Log(x), T.LogP1(-x)));
	}
	
	private static T LogTail<T>(T x, T a, T b, T logX, T logComplement) where T : IFloatingPointIeee754<T>
	{
		var fraction = ContinuedFraction(x, a, b);
		var result = a * logX + b * logComplement - LogBetaFunction.Calculate(a, b) + T.Log(fraction) - T.Log(a);

		return T.Min(T.Zero, result);
	}

	private static T ContinuedFraction<T>(T x, T a, T b) where T : IFloatingPointIeee754<T>
	{
		var one = T.One;
		var two = Numbers<T>.Two;

		var epsilon = Floats<T>.MachineEpsilon * Numbers<T>.Eight;
		var tiny = T.Sqrt(Floats<T>.MinPositive);

		var qab = a + b;
		var qap = a + one;
		var qam = a - one;

		var c = one;
		var d = one - qab * x / qap;

		d = one / Protect(d, tiny);

		var result = d;

		for (var i = 1; i <= MaxIterations; i++)
		{
			var m = T.CreateChecked(i);
			var m2 = two * m;

			var coefficient = (m / (a + m2)) * ((b - m) / (qam + m2)) * x;

			d = one / Protect(one + coefficient * d, tiny);
			c = Protect(one + coefficient / c, tiny);

			result *= d * c;
			coefficient = -((a + m) / (a + m2)) * ((qab + m) / (qap + m2)) * x;

			d = one / Protect(one + coefficient * d, tiny);
			c = Protect(one + coefficient / c, tiny);

			var delta = d * c;

			result *= delta;

			if (NumericUtils.Approximately(delta, one, epsilon))
				return result;
		}

		throw new ArithmeticException("The incomplete beta continued fraction failed to converge.");
	}

	private static T Protect<T>(T value, T minimum) where T : IFloatingPointIeee754<T>
		=> NumericUtils.LessThan(T.Abs(value), minimum) ? T.CopySign(minimum, value) : value;

	private static T Threshold<T>(T a, T b) where T : IFloatingPointIeee754<T> 
		=> RatioMath.FractionOfSum(a + T.One, b + T.One);

	private static bool IsValid<T>(T x, T a, T b) where T : IFloatingPointIeee754<T> 
		=> T.IsFinite(x) && T.IsFinite(a) && T.IsFinite(b) && 
		   NumericUtils.GreaterThanOrEqual(x, T.Zero) && NumericUtils.LessThanOrEqual(x, T.One) && 
		   NumericUtils.GreaterThan(a, T.Zero) && NumericUtils.GreaterThan(b, T.Zero);
}