using System.Numerics;
using MathForge.Numerical.Logarithmic;

namespace MathForge.Numerical.Functions.Specials.Zeta;

public static class HurwitzZetaFunction<T> where T : IFloatingPointIeee754<T>
{
	public static T Calculate(T s, T q)
	{
		return T.CreateSaturating(HurwitzZetaFunction.Calculate(double.CreateChecked(s), double.CreateChecked(q)));
	}

	public static T LogCalculate(T s, T q)
	{
		return T.CreateSaturating(HurwitzZetaFunction.LogCalculate(double.CreateChecked(s), double.CreateChecked(q)));
	}
}

public static class HurwitzZetaFunction
{
	// B(2k) / (2k)!
	private static readonly double[] Coefficients =
	[
		1.0 / 12.0,
		-1.0 / 720.0,
		1.0 / 30240.0,
		-1.0 / 1209600.0,
		1.0 / 47900160.0,
		-691.0 / 1307674368000.0,
		1.0 / 74724249600.0,
		-3617.0 / 10670622842880000.0
	];

	public static double Calculate(double s, double q)
	{
		return Math.Exp(LogCalculate(s, q));
	}

	public static double LogCalculate(double s, double q)
	{
		if (!double.IsFinite(s) || s <= 1.0)
			throw new ArgumentOutOfRangeException(nameof(s));

		if (double.IsNaN(q) || q <= 0.0)
			throw new ArgumentOutOfRangeException(nameof(q));

		if (double.IsPositiveInfinity(q))
			return double.NegativeInfinity;

		var logQ = Math.Log(q);
		var a = q;
		var sum = 0.0;
		
		while (a < 16.0 || s / a > 0.5)
		{
			var logRatio = Math.Log(a) - logQ;
			var term = Math.Exp(-s * logRatio);

			sum += term;

			if (term <= sum * 1e-16 && sum > 0.0)
				return -s * logQ + Math.Log(sum);

			var next = a + 1.0;

			if (next == a)
				throw new ArithmeticException("Hurwitz zeta argument cannot be shifted.");

			a = next;
		}

		var inverse = 1.0 / a;
		var logFactor = -s * (Math.Log(a) - logQ);
		var tail = a / (s - 1.0) + 0.5;

		var risingScaled = s * inverse;
		var previousMagnitude = double.PositiveInfinity;

		for (var i = 0; i < Coefficients.Length; i++)
		{
			var term = Coefficients[i] * risingScaled;

			var magnitude = Math.Abs(term);

			if (magnitude > previousMagnitude)
				break;

			tail += term;

			if (magnitude <= Math.Abs(tail) * 1e-16)
				break;

			previousMagnitude = magnitude;

			var order = 2.0 * i + 1.0;

			risingScaled *= ((s + order) * inverse) * ((s + order + 1.0) * inverse);
		}

		var logTail = logFactor + Math.Log(tail);
		var logSum = sum > 0.0
			? Math.Log(sum)
			: double.NegativeInfinity;

		return -s * logQ + LogMath.LogAddExp(logSum, logTail);
	}
}