using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Numerical.SpecialFunctions.Gamma;

/// <summary>
/// Evaluates the regularized lower and upper incomplete gamma functions.
/// </summary>
public static class RegularizedGamma
{
	/// <summary>The maximum number of numerical iterations.</summary>
	private const int MaxIterations = 100_000;
	
	/// <summary>
	/// Calculates the regularized lower incomplete gamma function.
	/// </summary>
	[Pure]
	public static T P<T>(T a, T x) where T : IFloatingPointIeee754<T> 
		=> T.Exp(LogP(a, x));

	/// <summary>
	/// Calculates the regularized upper incomplete gamma function.
	/// </summary>
	[Pure]
	public static T Q<T>(T a, T x) where T : IFloatingPointIeee754<T> 
		=> T.Exp(LogQ(a, x));
	
	/// <summary>
	/// Calculates the natural logarithm of the regularized
	/// lower incomplete gamma function.
	/// </summary>
	[Pure]
	public static T LogP<T>(T a, T x) where T : IFloatingPointIeee754<T>
	{
		Validate(a, x);

		if (T.IsNaN(x))
			return T.NaN;

		if (T.IsZero(x))
			return T.NegativeInfinity;

		if (T.IsPositiveInfinity(x))
			return T.Zero;

		if (NumericUtils.AreEqual(a, T.One))
			return LogMath.LogOneMinusExp(-x);

		return NumericUtils.LessThan(x, a + T.One)
			? EvaluateLogSeries(a, x)
			: LogMath.LogOneMinusExp(EvaluateLogContinuedFraction(a, x));
	}

	/// <summary>
	/// Calculates the natural logarithm of the regularized
	/// upper incomplete gamma function.
	/// </summary>
	[Pure]
	public static T LogQ<T>(T a, T x) where T : IFloatingPointIeee754<T>
	{
		Validate(a, x);

		if (T.IsNaN(x))
			return T.NaN;

		if (T.IsZero(x))
			return T.Zero;

		if (T.IsPositiveInfinity(x))
			return T.NegativeInfinity;

		if (NumericUtils.AreEqual(a, T.One))
			return -x;

		return NumericUtils.LessThan(x, a + T.One)
			? LogMath.LogOneMinusExp(EvaluateLogSeries(a, x))
			: EvaluateLogContinuedFraction(a, x);
	}

	/// <summary>
	/// Evaluates the continued fraction associated with
	/// the upper incomplete gamma function.
	/// </summary>
	/// <remarks>
	/// Intended for positive shape parameters and arguments
	/// in the continued fraction convergence region.
	/// </remarks>
	[Pure]
	public static T UpperContinuedFraction<T>(T a, T x)
		where T : IFloatingPointIeee754<T>
	{
		var tiny = Constants<T>.Tiny;
		var tolerance = Constants<T>.Tolerance;

		var b = (x - a) + T.One;
		var c = T.One / tiny;
		var d = T.One / Protect(b);

		var result = d;

		for (var i = 1; i <= MaxIterations; i++)
		{
			var n = T.CreateChecked(i);
			var an = n * (a - n);

			b += Numbers<T>.Two;

			d = Protect(T.FusedMultiplyAdd(an, d, b));
			c = Protect(b + an / c);

			d = T.One / d;

			var delta = d * c;

			result *= delta;

			if (NumericUtils.Approximately(delta, T.One, tolerance))
				return result;
		}

		throw new ArithmeticException("Incomplete gamma continued fraction did not converge.");
	}
	
	/// <summary>
	/// Evaluates the logarithm of the lower regularized gamma
	/// function using a convergent power series.
	/// </summary>
	private static T EvaluateLogSeries<T>(T a, T x) where T : IFloatingPointIeee754<T>
	{
		var term = T.One;
		var sum = T.One;
		var denominator = a;

		for (var i = 0; i < MaxIterations; i++)
		{
			denominator += T.One;

			term *= x / denominator;
			sum += term;

			if (NumericUtils.GreaterThan(T.Abs(term), T.Abs(sum) * Constants<T>.Tolerance))
				continue;

			var logFactor = a * T.Log(x) - x - LogGammaFunction.Calculate(a + T.One);

			return T.Min(T.Zero, logFactor + T.Log(sum));
		}

		throw new ArithmeticException("Regularized Gamma series did not converge.");
	}
	
	/// <summary>
	/// Evaluates the logarithm of the upper regularized gamma
	/// function using a continued fraction.
	/// </summary>
	private static T EvaluateLogContinuedFraction<T>(T a, T x)
		where T : IFloatingPointIeee754<T>
	{
		var fraction = UpperContinuedFraction(a, x);

		var logFactor =
			a * T.Log(x)
			- x
			- LogGammaFunction.Calculate(a);

		return T.Min(T.Zero, logFactor + T.Log(fraction));
	}

	/// <summary>
	/// Protects a denominator from becoming too close to zero.
	/// </summary>
	private static T Protect<T>(T value) where T : IFloatingPointIeee754<T>
	{
		return NumericUtils.LessThan(T.Abs(value), Constants<T>.Tiny)
			? T.CopySign(Constants<T>.Tiny, value)
			: value;
	}

	/// <summary>
	/// Validates the shape parameter and function argument.
	/// </summary>
	private static void Validate<T>(T a, T x) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNotFinite(a);
		MathGuard.ThrowIfNegativeOrZero(a);

		if (!T.IsNaN(x))
			MathGuard.ThrowIfNegative(x);
	}
	
	/// <summary>
	/// Contains type-specific numerical parameters.
	/// </summary>
	private static class Constants<T> where T : IFloatingPointIeee754<T>
	{
		/// <summary>The convergence tolerance multiplier.</summary>
		private static readonly T ToleranceMultiplier = Numbers<T>.Eight;

		/// <summary>The relative convergence tolerance.</summary>
		public static readonly T Tolerance = Floats<T>.MachineEpsilon * ToleranceMultiplier;

		/// <summary>The minimum protected denominator magnitude.</summary>
		public static readonly T Tiny = T.Sqrt(Floats<T>.MinPositive);
	}
}

