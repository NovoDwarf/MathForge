using JetBrains.Annotations;
using MathForge.Functions.Internals.Error;
using MathForge.Numerics.Exceptions;

namespace MathForge.Functions.Simple;

public static class ErrorFunction
{
	[Pure]
	public static double Calculate(double x, ErrorFunctionAlgorithm algorithm = ErrorFunctionAlgorithm.Auto)
	{
		return algorithm switch
		{
			ErrorFunctionAlgorithm.Auto => ErrorAbramowitzStegun.Calculate(x),
			ErrorFunctionAlgorithm.AbramowitzStegun => ErrorAbramowitzStegun.Calculate(x),

			_ => throw new ArgumentOutOfRangeException(nameof(algorithm))
		};
	}
}