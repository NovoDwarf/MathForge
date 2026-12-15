using System.Numerics;
using MathForge.Numerical.Functions.Specials.Error.Internals;

namespace MathForge.Numerical.Functions.Specials.Error;

/// <summary>
/// Evaluates the error function (erf).
/// </summary>
public static class ErrorFunction
{
	/// <summary>
	/// Calculates the error function using the specified algorithm.
	/// </summary>
	[Pure]
	public static T Calculate<T>(T x, ErrorFunctionAlgorithm algorithm = ErrorFunctionAlgorithm.Auto) where T : IFloatingPointIeee754<T>
	{
		return algorithm switch
		{
			ErrorFunctionAlgorithm.Auto => ErrorAbramowitzStegun.Calculate(x),
			ErrorFunctionAlgorithm.AbramowitzStegun => ErrorAbramowitzStegun.Calculate(x),
			ErrorFunctionAlgorithm.RegularizedGamma => ErrorRegularizedGamma.Calculate(x),
			_ => throw new ArgumentOutOfRangeException(nameof(algorithm))
		};
	}
}