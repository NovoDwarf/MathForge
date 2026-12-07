using MathForge.Numerics.Exceptions;

namespace MathForge.Numerical.Functions.Specials.Gamma;

public static class RegularizedGamma
{
	private const int MaxIterations = 100_000;
	private const double Epsilon = 1e-14;
	private const double Tiny = 1e-300;

	public static double P(double a, double x)
	{
		MathArgumentException.ThrowIfNotFinite(a);
		MathArgumentException.ThrowIfNegativeOrZero(a);
		MathArgumentException.ThrowIfNegative(x);
		
		switch (x)
		{
			case double.NaN: return double.NaN;
			case 0.0: return 0.0;
		}

		if (double.IsPositiveInfinity(x))
			return 1.0;

		if (a == 1.0)
			return -double.ExpM1(-x);

		if (x < a + 1.0)
			return EvaluateSeries(a, x);

		return Math.Clamp(1.0 - EvaluateContinuedFraction(a, x), 0.0, 1.0);
	}

	public static double Q(double a, double x)
	{
		MathArgumentException.ThrowIfNotFinite(a);
		MathArgumentException.ThrowIfNegativeOrZero(a);
		MathArgumentException.ThrowIfNegative(x);
		
		switch (x)
		{
			case double.NaN: return double.NaN;
			case 0.0: return 1.0;
		}

		if (double.IsPositiveInfinity(x))
			return 0.0;

		if (a == 1.0)
			return Math.Exp(-x);

		if (x < a + 1.0)
			return Math.Clamp(1.0 - EvaluateSeries(a, x), 0.0, 1.0);

		return EvaluateContinuedFraction(a, x);
	}

	private static double EvaluateSeries(double a, double x)
	{
		var term = 1.0;
		var sum = 1.0;

		for (var i = 1; i <= MaxIterations; i++)
		{
			term *= x / (a + i);
			sum += term;

			if (!(Math.Abs(term) <= Math.Abs(sum) * Epsilon))
				continue;
			
			var logFactor = a * Math.Log(x) - x - LogGammaFunction.Calculate(a + 1.0);

			return Math.Clamp(Math.Exp(logFactor + Math.Log(sum)), 0.0, 1.0);
		}

		throw new ArithmeticException("Regularized Gamma series did not converge.");
	}

	private static double EvaluateContinuedFraction(double a, double x)
	{
		var b = x + 1.0 - a;
		var c = 1.0 / Tiny;
		var d = 1.0 / Protect(b);

		var h = d;

		for (var i = 1; i <= MaxIterations; i++)
		{
			var an = -(double)i * (i - a);

			b += 2.0;

			d = Protect(an * d + b);
			c = Protect(b + an / c);

			d = 1.0 / d;

			var delta = d * c;

			h *= delta;

			if (!(Math.Abs(delta - 1.0) <= Epsilon))
				continue;
			
			var logFactor = a * Math.Log(x) - x - LogGammaFunction.Calculate(a);

			return Math.Clamp(Math.Exp(logFactor + Math.Log(h)), 0.0, 1.0);
		}

		throw new ArithmeticException("Regularized Gamma continued fraction did not converge.");
	}

	private static double Protect(double value)
	{
		return Math.Abs(value) < Tiny
			? Math.CopySign(Tiny, value)
			: value;
	}
}

