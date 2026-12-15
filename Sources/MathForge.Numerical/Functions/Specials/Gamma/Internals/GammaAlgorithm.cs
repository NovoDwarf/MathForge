namespace MathForge.Numerical.Functions.Specials.Gamma.Internals;

/// <summary>
/// Specifies the algorithm used to evaluate the gamma function.
/// </summary>
public enum GammaAlgorithm
{
	/// <summary>Uses the eight-coefficient Lanczos approximation.</summary>
	Lanczos = 0,

	/// <summary>Uses the Numerical Recipes approximation.</summary>
	NumericalRecipes = 1,

	/// <summary>Automatically selects an evaluation algorithm.</summary>
	Auto = 2
}