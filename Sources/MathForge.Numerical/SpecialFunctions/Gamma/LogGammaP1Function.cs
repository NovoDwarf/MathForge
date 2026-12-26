using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Constants;

namespace MathForge.Numerical.SpecialFunctions.Gamma;

/// <summary>
/// Calculates the logarithm of the gamma function
/// evaluated at one plus the argument.
/// </summary>
public static class LogGammaP1Function
{
	/// <summary>Calculates log(Gamma(1 + x)).</summary>
	[Pure]
	public static T Calculate<T>(T x) where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(x) || NumericUtils.LessThan(x, -T.One))
			return T.NaN;

		if (NumericUtils.AreEqual(x, -T.One) || T.IsPositiveInfinity(x))
			return T.PositiveInfinity;

		if (T.IsZero(x) || NumericUtils.AreEqual(x, T.One))
			return T.Zero;

		if (NumericUtils.LessThanOrEqual(T.Abs(x), Constants<T>.Threshold))
		{
			var polynomial = T.FusedMultiplyAdd(Constants<T>.C4, x, Constants<T>.C3);

			polynomial = T.FusedMultiplyAdd(polynomial, x, Constants<T>.C2);
			polynomial = T.FusedMultiplyAdd(polynomial, x, Constants<T>.C1);

			return x * polynomial;
		}

		return LogGammaFunction.Calculate(T.One + x);
	}

	private static class Constants<T> where T : IFloatingPointIeee754<T>
	{
		public static readonly T Threshold = T.CreateChecked(1e-4);

		public static readonly T C1 = -T.CreateChecked(0.57721566490153286061);

		public static readonly T C2 = T.CreateChecked(1.64493406684822643647) / Numbers<T>.Two;

		public static readonly T C3 = -T.CreateChecked(1.20205690315959428540) / Numbers<T>.Three;

		public static readonly T C4 = T.CreateChecked(1.08232323371113819152) / Numbers<T>.Four;
	}
}