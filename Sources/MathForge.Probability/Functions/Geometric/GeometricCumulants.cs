using System.Numerics;
using MathForge.Numerical.Polynomials;

namespace MathForge.Functions.Geometric;

public static class GeometricCumulants
{
	public static T Calculate<T>(T probability, int order) where T : IFloatingPointIeee754<T>
	{
		if (!T.IsFinite(probability) || probability <= T.Zero || probability > T.One)
			throw new ArgumentOutOfRangeException(nameof(probability));

		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(order);

        if (order == 1)
			return T.One / probability;

		if (probability == T.One)
			return T.Zero;

		var q = T.One - probability;
		var polynomial = EulerianPolynomial.Evaluate(order - 1, q);
		var logResult = T.Log(q) + T.Log(polynomial) - T.CreateChecked(order) * T.Log(probability);

		return T.Exp(logResult);
	}
}