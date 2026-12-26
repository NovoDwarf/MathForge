using MathForge.Numerical.SpecialFunctions.Zeta.Internals;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerical.SpecialFunctions.Zeta;

/// <summary>Evaluates the Riemann zeta function for a real argument.</summary>
public static class RiemannZetaFunction
{
	/// <summary>Evaluates the Riemann zeta function for a real argument.</summary>
	[Pure]
	public static double Calculate(double s, RiemannZetaAlgorithm algorithm = RiemannZetaAlgorithm.Auto)
	{
		MathGuard.ThrowIfIsNaN(s);

		if (double.IsPositiveInfinity(s))
			return 1.0;

		if (double.IsNegativeInfinity(s))
			return double.NaN;

		return s switch
		{
			1.0 => double.PositiveInfinity,
			0.0 => -0.5,
			_ => algorithm switch
			{
				RiemannZetaAlgorithm.Auto => CalculateAuto(s),
				RiemannZetaAlgorithm.EulerMaclaurin => RiemannZetaEulerMaclaurin.Calculate(s),
				RiemannZetaAlgorithm.DirichletEta => RiemannZetaDirichletEta.Calculate(s),
				RiemannZetaAlgorithm.Reflection => RiemannZetaReflection.Calculate(s),
				_ => throw new ArgumentOutOfRangeException(nameof(algorithm))
			}
		};
	}

	private static double CalculateAuto(double s)
	{
		return NumericUtils.GreaterThan(s, 1.0)
			? RiemannZetaEulerMaclaurin.Calculate(s) 
			: CalculateAnalyticContinuation(s);
	}

	private static double CalculateAnalyticContinuation(double s)
	{
		return s switch
		{
			0.0 => -0.5,
			> 0.0 => RiemannZetaDirichletEta.Calculate(s),
			_ => RiemannZetaReflection.Calculate(s)
		};
	}
}