using MathForge.Numerics;
using MathForge.Numerics.Exceptions;
using System.Numerics;
using MathForge.Numerical.Polynomials;

namespace MathForge.Distributions.Univariate.Discrete.Geometric;

/// <summary>Computes cumulants for the geometric distribution.</summary>
public static class GeometricCumulants
{
	/// <summary>Evaluates the cumulant of the requested order.</summary>
	[Pure]
	public static T Calculate<T>(T probability, int order) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNotProbability(probability);
		MathGuard.ThrowIfNegativeOrZero(probability);

		MathGuard.ThrowIfNegativeOrZero(order);

		if (order == 1)
			return T.One / probability;

		if (NumericUtils.AreEqual(probability, T.One))
			return T.Zero;

		var q = T.One - probability;
		var polynomial = EulerianPolynomial.Evaluate(order - 1, q);
		var logResult = T.Log(q) + T.Log(polynomial) - T.CreateChecked(order) * T.Log(probability);

		return T.Exp(logResult);
	}
}
