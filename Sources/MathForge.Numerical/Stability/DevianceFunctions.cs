using System.Numerics;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Numerical.Stability;

public static class DevianceFunctions
{
	public static T Calculate<T>(T x, T mean) where T : IFloatingPointIeee754<T>
	{
		if (!T.IsFinite(x) || !T.IsFinite(mean) || x < T.Zero || mean < T.Zero)
			return T.NaN;

		if (x == mean)
			return T.Zero;

		if (x == T.Zero)
			return mean;

		if (mean == T.Zero)
			return T.PositiveInfinity;

		var difference = x - mean;
		var maximum = T.Max(x, mean);

		var v = (difference / maximum) / (x / maximum + mean / maximum);

		if (T.Abs(v) < T.CreateChecked(0.1))
			return CalculateSeries(x, difference, v);

		return T.FusedMultiplyAdd(x, LogMath.LogRatio(x, mean), -difference);
	}

	private static T CalculateSeries<T>(T x, T difference, T v) where T : IFloatingPointIeee754<T>
	{
		var two = T.CreateChecked(2);
		var squared = v * v;

		var sum = difference * v;
		var term = x * v;

		for (var j = 1; j <= 64; j++)
		{
			term *= squared;

			var correction = term * (two / T.CreateChecked(2 * j + 1));
			var next = sum + correction;

			if (next == sum)
				break;

			sum = next;
		}

		return sum;
	}
}