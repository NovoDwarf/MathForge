using MathForge.Numerics.Constants;
using System.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Summation;

namespace MathForge.Numerical.SpecialFunctions.Harmonic;

/// <summary>Evaluates harmonic numbers using a small table and an asymptotic expansion.</summary>
public static class HarmonicNumber<T> where T : IFloatingPointIeee754<T>
{
	private const int TableSize = 64;

	private static readonly T[] Table = BuildTable();

	/// <summary>Returns the sum through index n.</summary>
	[Pure]
	public static T Calculate(long n)
	{
		MathArgumentException.ThrowIfNegative(n);

		if (n <= TableSize)
			return Table[(int)n];

		var x = T.CreateChecked(n);

		var inverse = T.One / x;
		var squared = inverse * inverse;

		var correction = squared * (
			-T.One / Numbers<T>.Twelve
			+ squared * (
				T.One / T.CreateChecked(120.0)
				+ squared * (
					-T.One / T.CreateChecked(252.0)
					+ squared * (
						T.One / T.CreateChecked(240.0)
						- squared / T.CreateChecked(132.0)))));

		return T.Log(x) + Maths<T>.EulerMascheroni + Fractions<T>.Half * inverse + correction;
	}

	private static T[] BuildTable()
	{
		var table = new T[TableSize + 1];
		var sum = new CompensatedSum<T>();

		for (var i = 1; i <= TableSize; i++)
		{
			sum.Add(T.One / T.CreateChecked(i));
			table[i] = sum.Value;
		}

		return table;
	}
}
