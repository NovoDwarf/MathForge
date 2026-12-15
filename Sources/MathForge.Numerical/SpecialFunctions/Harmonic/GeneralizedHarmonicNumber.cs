using System.Numerics;
using MathForge.Numerical.Series.Summation;
using MathForge.Numerical.Summation;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerical.Functions.Special.Harmonic;

public static class GeneralizedHarmonicNumber
{
	private const int DirectThreshold = 64;
	
	public static T Calculate<T>(long n, T s) where T : IFloatingPointIeee754<T>
	{
		return T.CreateSaturating(Calculate(n, double.CreateChecked(s)));
	}

	public static double Calculate(long n, double s)
	{
        MathArgumentException.ThrowIfNegative(n);
        MathArgumentException.ThrowIfNotFinite(s);

        return n switch
        {
	        0 => 0.0,
	        1 => 1.0,
	        _ => s switch
	        {
		        0.0 => n,
		        1.0 => HarmonicNumber.Calculate(n),
		        _ => SumRange(1, n, s)
	        }
        };
	}

	public static double SumRange(long first, long last, double s)
	{
		return Math.Exp(LogSumRange(first, last, s));
	}

	public static double LogSumRange(long first, long last, double s)
	{
		MathArgumentException.ThrowIfLessThan(first, 1);
		MathArgumentException.ThrowIfNotFinite(s);

		if (last < first)
			return double.NegativeInfinity;

		if (first == last)
			return -s * Math.Log(first);

		if (s == 0.0)
			return Math.Log(last - first + 1.0);

		var anchor = s >= 0.0 ? first : last;
		var sum = new CompensatedSum<double>();
		var start = first;

		// Ensure that the Euler–Maclaurin expansion
		// starts sufficiently far from the origin.
		var threshold = Math.Max(DirectThreshold, 2.0 * Math.Abs(s));

		while (start < last && (start < threshold || last - start < DirectThreshold))
		{
			sum.Add(PowerSeriesSummation.ScaledPower(start, anchor, s));
			start++;
		}
			
		sum.Add(start == last
			? PowerSeriesSummation.ScaledPower(last, anchor, s)
			: PowerSeriesSummation.FiniteSum(start, last, anchor, s));

		return -s * Math.Log(anchor) + Math.Log(sum.Value);
	}
}