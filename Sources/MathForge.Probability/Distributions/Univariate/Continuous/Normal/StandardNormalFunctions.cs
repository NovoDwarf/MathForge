using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerics;
using MathForge.Numerics.Constants;

namespace MathForge.Distributions.Univariate.Continuous.Normal;

/// <summary>
/// Provides probability and moment functions for the
/// standard normal distribution.
/// </summary>
public static partial class StandardNormalFunctions
{
	#region Numerical Helpers

	/// <summary>
	/// Calculates the logarithm of the asymptotic Mills ratio.
	/// </summary>
	private static T LogMillsRatio<T>(T x) where T : IFloatingPointIeee754<T>
	{
		var inverse = T.One / x;
		var inverseSquared = inverse * inverse;

		var term = T.One;
		var correction = T.Zero;

		for (var n = 1; n <= 100; n++)
		{
			var coefficient = T.CreateChecked(2 * n - 1);

			var next = -term * coefficient * inverseSquared;

			if (NumericUtils.GreaterThanOrEqual(T.Abs(next), T.Abs(term)))
				break;

			correction += next;
			term = next;

			if (NumericUtils.ApproximatelyZero(term, Floats<T>.MachineEpsilon))
				break;
		}

		return T.LogP1(correction) - T.Log(x);
	}

	private static T EvaluatePolynomial<T>(ReadOnlySpan<T> coefficients, T x) where T : IFloatingPointIeee754<T>
	{
		var result = coefficients[0];

		for (var i = 1; i < coefficients.Length; i++)
			result = T.FusedMultiplyAdd(result, x, coefficients[i]);

		return result;
	}

	private static T EvaluateTailPolynomial<T>(ReadOnlySpan<T> coefficients, T x) where T : IFloatingPointIeee754<T>
		=> T.FusedMultiplyAdd(EvaluatePolynomial(coefficients, x), x, T.One);

	#endregion

	private static class Constants<T> where T : IFloatingPointIeee754<T>
	{
		public static readonly T LowerThreshold = T.CreateChecked(0.02425);

		public static readonly T UpperThreshold = T.One - LowerThreshold;

		public static readonly T AsymptoticThreshold = Numbers<T>.Ten;

		public static readonly T NarrowIntervalThreshold = T.CreateChecked(1e-3);

		public static readonly UnivariateMoments<T> Moments = new(T.Zero, T.One, T.Zero, T.Zero);

		public static readonly T[] A =
		[
			T.CreateChecked(-3.969683028665376e+01),
			T.CreateChecked(2.209460984245205e+02),
			T.CreateChecked(-2.759285104469687e+02),
			T.CreateChecked(1.383577518672690e+02),
			T.CreateChecked(-3.066479806614716e+01),
			T.CreateChecked(2.506628277459239e+00)
		];

		public static readonly T[] B =
		[
			T.CreateChecked(-5.447609879822406e+01),
			T.CreateChecked(1.615858368580409e+02),
			T.CreateChecked(-1.556989798598866e+02),
			T.CreateChecked(6.680131188771972e+01),
			T.CreateChecked(-1.328068155288572e+01)
		];

		public static readonly T[] C =
		[
			T.CreateChecked(-7.784894002430293e-03),
			T.CreateChecked(-3.223964580411365e-01),
			T.CreateChecked(-2.400758277161838e+00),
			T.CreateChecked(-2.549732539343734e+00),
			T.CreateChecked(4.374664141464968e+00),
			T.CreateChecked(2.938163982698783e+00)
		];

		public static readonly T[] D =
		[
			T.CreateChecked(7.784695709041462e-03),
			T.CreateChecked(3.224671290700398e-01),
			T.CreateChecked(2.445134137142996e+00),
			T.CreateChecked(3.754408661907416e+00)
		];
	}
}
