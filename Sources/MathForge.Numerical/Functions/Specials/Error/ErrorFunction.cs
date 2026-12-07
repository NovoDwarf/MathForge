using JetBrains.Annotations;
using MathForge.Numerical.Functions.Specials.Error.Internals;

namespace MathForge.Numerical.Functions.Specials.Error;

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