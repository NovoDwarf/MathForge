using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Numerical.Stability;

/// <summary>Evaluates the deviance contribution used in probability calculations.</summary>
public static class DevianceFunctions
{
	/// <summary>Evaluates the deviance contribution used in probability calculations.</summary>
	/// <typeparam name="T">Numeric representation used for the calculation.</typeparam>
	public static T Calculate<T>(T x, T mean) where T : IFloatingPointIeee754<T>
	{
		if (!T.IsFinite(x) || !T.IsFinite(mean) || NumericUtils.LessThan(x, T.Zero) || NumericUtils.LessThan(mean, T.Zero))
			return T.NaN;

		if (NumericUtils.AreEqual(x, mean))
			return T.Zero;

		if (NumericUtils.AreEqual(x, T.Zero))
			return mean;

		if (NumericUtils.AreEqual(mean, T.Zero))
			return T.PositiveInfinity;

		var difference = x - mean;
		var maximum = T.Max(x, mean);

		var v = (difference / maximum) / (x / maximum + mean / maximum);

		if (NumericUtils.LessThan(T.Abs(v), T.CreateChecked(0.1)))
			return CalculateSeries(x, difference, v);

		return T.FusedMultiplyAdd(x, LogMath.LogRatio(x, mean), -difference);
	}

	private static T CalculateSeries<T>(T x, T difference, T v) where T : IFloatingPointIeee754<T>
	{
		var two = Numbers<T>.Two;
		var squared = v * v;

		var sum = difference * v;
		var term = x * v;

		for (var j = 1; j <= 64; j++)
		{
			term *= squared;

			var correction = term * (two / T.CreateChecked(2 * j + 1));
			var next = sum + correction;

			if (NumericUtils.AreEqual(next, sum))
				break;

			sum = next;
		}

		return sum;
	}
}