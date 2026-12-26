using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerical.Polynomials;

public static class EulerianPolynomial
{
	public static T Evaluate<T>(int order, T x) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNegative(order);

		if (order <= 1 || NumericUtils.AreEqual(x, T.Zero))
			return T.One;

		var coefficients = GetCoefficients(order);

		return HornerPolynomial.Evaluate(coefficients, x);
	}

	public static BigInteger[] GetCoefficients(int order)
	{
		MathGuard.ThrowIfNegative(order);

		if (order <= 1)
			return [BigInteger.One];

		var coefficients = new BigInteger[order];

		coefficients[0] = BigInteger.One;

		for (var n = 2; n <= order; n++)
		for (var k = n - 1; k >= 0; k--)
		{
			var left = (k + 1) * coefficients[k];
			var right = k > 0
				? (n - k) * coefficients[k - 1]
				: BigInteger.Zero;

			coefficients[k] = left + right;
		}

		return coefficients;
	}
}