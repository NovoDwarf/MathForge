using System.Numerics;

namespace MathForge.Numerical.Functions.Specials.Beta;

/// <summary>
/// Evaluates the beta function.
/// </summary>
public static class BetaFunction
{
	/// <summary>
	/// Calculates the beta function for two positive shape parameters.
	/// </summary>
	/// <typeparam name="T">The floating-point numeric type.</typeparam>
	/// <param name="a">The first shape parameter.</param>
	/// <param name="b">The second shape parameter.</param>
	/// <returns>The value of the beta function.</returns>
	[Pure]
	public static T Calculate<T>(T a, T b) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogBetaFunction.Calculate(a, b));
}