using System.Numerics;
using MathForge.Numerical.Functions.Specials.Error.Internals;

namespace MathForge.Numerical.Functions.Specials.Error;

/// <summary>
/// Evaluates the inverse error function (erf⁻¹).
/// </summary>
public static class ErrorInverseFunction
{
	/// <summary>
	/// Calculates the inverse error function using the specified algorithm.
	/// </summary>
	[Pure]
	public static T Calculate<T>(T y, ErrorInverseFunctionAlgorithm algorithm = ErrorInverseFunctionAlgorithm.Auto) where T : IFloatingPointIeee754<T>
	{
		return algorithm switch
		{
			ErrorInverseFunctionAlgorithm.Auto => ErrorInverseWinitzki.Calculate(y),
			ErrorInverseFunctionAlgorithm.Winitzki => ErrorInverseWinitzki.Calculate(y),
			_ => throw new ArgumentOutOfRangeException(nameof(algorithm))
		};
	}
}