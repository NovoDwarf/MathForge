using JetBrains.Annotations;
using MathForge.Numerical.Series.Transformations;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerical.Functions.Specials.Zeta.Internals;

internal static class RiemannZetaDirichletEta
{
	private const int MaxIterations = 64;

	[Pure]
	public static double Calculate(double s)
	{
		MathArgumentException.ThrowIfIsNaN(s);
		MathArgumentException.ThrowIfNegative(s);

		switch (s)
		{
			case 1.0: return double.PositiveInfinity;
			case 0.0: return -0.5;
		}

		if (double.IsPositiveInfinity(s))
			return 1.0;

		var eta = CalculateEta(s);
		var denominator = -double.ExpM1((1.0 - s) * Math.Log(2.0));

		return eta / denominator;
	}

	private static double CalculateEta(double s)
	{
		Span<double> terms = stackalloc double[MaxIterations];

		for (var i = 0; i < terms.Length; i++) 
			terms[i] = Math.Pow(i + 1.0, -s);

		return EulerSeriesTransformation.CalculateInPlace(terms);
	}
}