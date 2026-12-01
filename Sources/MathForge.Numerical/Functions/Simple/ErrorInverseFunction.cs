using JetBrains.Annotations;
using MathForge.LinearAlgebra.Vectors;
using MathForge.Numerics.Exceptions;
using Range = MathForge.LinearAlgebra.Vectors.Range;


namespace MathForge.Functions.Simple;

public static class ErrorInverseFunction
{
	private const double A = 0.147;

	[Pure]
	public static double Calculate(double y)
	{
		MathArgumentException.ThrowIfNotInRange(y, Range.New(-1d, 1d));

		var sign = y < 0 ? -1 : 1;
		y = Math.Abs(y);

		var term1 = 2.0 / (Math.PI * A) + 0.5 * Math.Log(1.0 - y * y);
		var term2 = 0.5 / A * Math.Log(1.0 - y * y);
		var inner = term1 - term2;

		if (inner < 0)
			inner = 0;

		var result = sign * Math.Sqrt(Math.Sqrt(inner * inner - 1.0 / A * Math.Log(1.0 - y * y)) - inner);

		return result;
	}
}