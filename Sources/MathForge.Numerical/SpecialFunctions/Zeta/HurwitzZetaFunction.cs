using MathForge.Numerical.Series.Summation;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Constants;
using System.Numerics;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Numerical.SpecialFunctions.Zeta;

/// <summary>Evaluates the Hurwitz zeta function for real s greater than one and positive q.</summary>
public static class HurwitzZetaFunction<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Returns the value of the convergent series.</summary>
	[Pure]
	public static T Calculate(T s, T q) 
		=> T.Exp(LogCalculate(s, q));

	/// <summary>Returns the logarithm using a scaled Euler-Maclaurin tail.</summary>
	[Pure]
	public static T LogCalculate(T s, T q)
	{
		MathArgumentException.ThrowIfNotFinite(s);
		MathArgumentException.ThrowIfLessThanOrEqual(s, T.One);

		if (T.IsPositiveInfinity(q))
			return T.NegativeInfinity;

		MathArgumentException.ThrowIfNotFinite(q);
		MathArgumentException.ThrowIfNegativeOrZero(q);

		var logQ = T.Log(q);
		var a = q;
		var sum = T.Zero;

		while (a < T.CreateChecked(16) || s / a > Fractions<T>.Half)
		{
			var logRatio = T.Log(a) - logQ;
			var term = T.Exp(-s * logRatio);

			sum += term;

			if (term <= sum * Floats<T>.MachineEpsilon && sum > T.Zero)
				return -s * logQ + T.Log(sum);

			var next = a + T.One;

			if (next == a)
				throw new ArithmeticException("Hurwitz zeta argument cannot be shifted.");

			a = next;
		}

		var logFactor = -s * (T.Log(a) - logQ);
		var tail = EvaluateScaledTail(s, a);
		var logTail = logFactor + T.Log(tail);
		var logSum = sum > T.Zero
			? T.Log(sum)
			: T.NegativeInfinity;

		return -s * logQ + LogMath.LogAddExp(logSum, logTail);
	}

	private static T EvaluateScaledTail(T s, T a)
	{
		var inverse = T.One / a;
		var tail = a / (s - T.One) + Fractions<T>.Half;

		var risingScaled = s * inverse;
		var previousMagnitude = T.PositiveInfinity;

		var coefficients = EulerMaclaurinCoefficients<T>.Values;
		for (var i = 0; i < coefficients.Length; i++)
		{
			var term = coefficients[i] * risingScaled;

			var magnitude = T.Abs(term);

			if (magnitude > previousMagnitude)
				break;

			tail += term;

			if (magnitude <= T.Abs(tail) * Floats<T>.MachineEpsilon)
				break;

			previousMagnitude = magnitude;

			var order = Numbers<T>.Two * T.CreateChecked(i) + T.One;

			risingScaled *= ((s + order) * inverse) * ((s + order + T.One) * inverse);
		}

		return tail;
	}
}
