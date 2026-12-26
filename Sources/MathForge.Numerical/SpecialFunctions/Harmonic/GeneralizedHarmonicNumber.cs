using MathForge.Numerics;
using MathForge.Numerics.Constants;
using System.Numerics;
using MathForge.Numerical.Series.Summation;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Summation;

namespace MathForge.Numerical.SpecialFunctions.Harmonic;

/// <summary>
/// Sums inverse powers of positive integers.
/// </summary>
public static class GeneralizedHarmonicNumber<T> where T : IFloatingPointIeee754<T>
{
	private const int DirectThreshold = 64;

	/// <summary>
	/// Returns the sum through index n.
	/// </summary>
	[Pure]
	public static T Calculate(long n, T s)
	{
		MathGuard.ThrowIfNegative(n);
		MathGuard.ThrowIfNotFinite(s);

		if (n <= 1 || NumericUtils.AreEqual(s, T.Zero))
			return T.CreateChecked(n);

		return NumericUtils.AreEqual(s, T.One) ? HarmonicNumber<T>.Calculate(n) : SumRange(1, n, s);
	}

	/// <summary>
	/// Sums terms over the inclusive index range.
	/// </summary>
	[Pure]
	public static T SumRange(long first, long last, T s)
		=> T.Exp(LogSumRange(first, last, s));

	/// <summary>
	/// Returns the natural logarithm of the sum over the inclusive index range.
	/// </summary>
	[Pure]
	public static T LogSumRange(long first, long last, T s)
	{
		MathGuard.ThrowIfLessThan(first, 1);
		MathGuard.ThrowIfNotFinite(s);

		if (last < first)
			return T.NegativeInfinity;

		if (first == last)
			return -s * T.Log(T.CreateChecked(first));

		if (NumericUtils.AreEqual(s, T.Zero))
			return T.Log(T.CreateChecked(last - first + 1));

		var anchor = T.CreateChecked(NumericUtils.GreaterThanOrEqual(s, T.Zero) ? first : last);
		var sum = new CompensatedSum<T>();
		var start = first;

		// Ensure that the Euler–Maclaurin expansion starts sufficiently far from the origin.
		var threshold = T.Max(T.CreateChecked(DirectThreshold), Numbers<T>.Two * T.Abs(s));

		while (start < last && (NumericUtils.LessThan(T.CreateChecked(start), threshold) || last - start < DirectThreshold))
		{
			sum.Add(PowerSeriesSummation<T>.ScaledPower(T.CreateChecked(start), anchor, s));
			start++;
		}

		sum.Add(start == last
			? PowerSeriesSummation<T>.ScaledPower(T.CreateChecked(last), anchor, s)
			: PowerSeriesSummation<T>.FiniteSum(T.CreateChecked(start), T.CreateChecked(last), anchor, s));

		return -s * T.Log(anchor) + T.Log(sum.Value);
	}
}
