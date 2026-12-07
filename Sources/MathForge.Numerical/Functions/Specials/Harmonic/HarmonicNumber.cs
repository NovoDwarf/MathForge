using System.Numerics;
using MathForge.Numerical.Summation;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerical.Functions.Specials.Harmonic;

public static class HarmonicNumber
{
	private const double EulerMascheroni = 0.57721566490153286060651209;
	private const int TableSize = 64;

	private static readonly double[] Table = BuildTable();

	public static T Calculate<T>(long n) where T : IFloatingPointIeee754<T>
	{
		return T.CreateSaturating(Calculate(n));
	}

	public static double Calculate(long n)
	{
        MathArgumentException.ThrowIfNegative(n);

        if (n <= TableSize)
			return Table[(int)n];

		var x = (double)n;

		var inverse = 1.0 / x;
		var squared = inverse * inverse;

		var correction = squared * (
			-1.0 / 12.0
			+ squared * (
				1.0 / 120.0
				+ squared * (
					-1.0 / 252.0
					+ squared * (
						1.0 / 240.0
						- squared / 132.0))));

		return Math.Log(x) + EulerMascheroni + 0.5 * inverse + correction;
	}

	private static double[] BuildTable()
	{
		var table = new double[TableSize + 1];
		var sum = new CompensatedSum<double>();

		for (var i = 1; i <= TableSize; i++)
		{
			sum.Add(1.0 / i);
			table[i] = sum.Value;
		}

		return table;
	}
}