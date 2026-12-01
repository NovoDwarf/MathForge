using JetBrains.Annotations;
using MathForge.Numerics.Exceptions;

namespace MathForge.Functions.Internals.RiemannZeta;

internal static class RiemannZetaDirichletEta
{
	private const int MaxIterations = 64;

	[Pure]
	public static double Calculate(double s)
	{
		MathArgumentException.ThrowIfIsNaN(s);
		MathArgumentException.ThrowIfNegative(s);

		if (s == 1.0)
			return double.PositiveInfinity;

		if (s == 0.0)
			return -0.5;

		if (double.IsPositiveInfinity(s))
			return 1.0;

		var eta = CalculateEta(s);
		var denominator = -double.ExpM1((1.0 - s) * Math.Log(2.0));

		return eta / denominator;
	}

	private static double CalculateEta(double s)
	{
		Span<double> differences = stackalloc double[MaxIterations];

		for (var i = 0; i < differences.Length; i++)
			differences[i] = Math.Pow(i + 1.0, -s);

		var sum = 0.0;
		var compensation = 0.0;
		var weight = 0.5;

		for (var n = 0; n < MaxIterations; n++)
		{
			var term = differences[0] * weight;
			var corrected = term - compensation;
			var next = sum + corrected;

			compensation = next - sum - corrected;
			sum = next;

			var count = MaxIterations - n - 1;

			for (var k = 0; k < count; k++) 
				differences[k] -= differences[k + 1];

			weight *= 0.5;
		}

		return sum;
	}
}