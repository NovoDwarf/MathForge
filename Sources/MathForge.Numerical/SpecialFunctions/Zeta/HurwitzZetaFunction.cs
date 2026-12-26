using MathForge.Numerical.Series.Summation;
using MathForge.Numerics;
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
		MathGuard.ThrowIfNotFinite(s);
		MathGuard.ThrowIfLessThanOrEqual(s, T.One);

		if (T.IsPositiveInfinity(q))
			return T.NegativeInfinity;

		MathGuard.ThrowIfNotFinite(q);
		MathGuard.ThrowIfNegativeOrZero(q);

		var logQ = T.Log(q);
		var a = q;
		var sum = T.Zero;

		while (NumericUtils.LessThan(a, T.CreateChecked(16)) || NumericUtils.GreaterThan(s / a, Fractions<T>.Half))
		{
			var logRatio = T.Log(a) - logQ;
			var term = T.Exp(-s * logRatio);

			sum += term;

			if (NumericUtils.LessThanOrEqual(term, sum * Floats<T>.MachineEpsilon) && NumericUtils.GreaterThan(sum, T.Zero))
				return -s * logQ + T.Log(sum);

			var next = a + T.One;

			MathGuard.ThrowIfEquals(next, a, MathGuardExceptionKind.Arithmetic, null, "Hurwitz zeta argument cannot be shifted.");

			a = next;
		}

		var logFactor = -s * (T.Log(a) - logQ);
		var tail = EvaluateScaledTail(s, a);
		var logTail = logFactor + T.Log(tail);
		var logSum = NumericUtils.GreaterThan(sum, T.Zero)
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

			if (NumericUtils.GreaterThan(magnitude, previousMagnitude))
				break;

			tail += term;

			if (NumericUtils.LessThanOrEqual(magnitude, T.Abs(tail) * Floats<T>.MachineEpsilon))
				break;

			previousMagnitude = magnitude;

			var order = Numbers<T>.Two * T.CreateChecked(i) + T.One;

			risingScaled *= ((s + order) * inverse) * ((s + order + T.One) * inverse);
		}

		return tail;
	}
}
