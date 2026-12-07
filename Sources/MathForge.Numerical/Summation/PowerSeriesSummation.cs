namespace MathForge.Numerical.Summation;

public static class PowerSeriesSummation
{
	public static double ScaledPower(
		double x,
		double anchor,
		double s)
	{
		var relative = (x - anchor) / anchor;

		var logRatio = relative > -1.0
			? double.LogP1(relative)
			: Math.Log(x) - Math.Log(anchor);

		return Math.Exp(-s * logRatio);
	}

	public static double ScaledDerivative(
		double x,
		double anchor,
		double s,
		int order)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		var result = ScaledPower(x, anchor, s);

		for (var i = 0; i < order; i++)
		{
			result *= -(s + i) / x;
		}

		return result;
	}

	public static double ScaledIntegral(
		double a,
		double b,
		double anchor,
		double s)
	{
		var fa = ScaledPower(a, anchor, s);
		var fb = ScaledPower(b, anchor, s);

		var exponent = 1.0 - s;
		var logRatio = double.LogP1((b - a) / a);

		return exponent switch
		{
			0.0 => a * fa * logRatio,

			> 0.0 => b * fb *
			         (-double.ExpM1(-exponent * logRatio))
			         / exponent,

			_ => a * fa *
			     double.ExpM1(exponent * logRatio)
			     / exponent
		};
	}

	public static double FiniteSum(
		double a,
		double b,
		double anchor,
		double s,
		int correctionTerms = 6)
	{
		return EulerMaclaurinSummation.Calculate(
			a,
			b,
			x => ScaledPower(x, anchor, s),
			(lower, upper) =>
				ScaledIntegral(lower, upper, anchor, s),
			(x, order) =>
				ScaledDerivative(x, anchor, s, order),
			correctionTerms);
	}
}