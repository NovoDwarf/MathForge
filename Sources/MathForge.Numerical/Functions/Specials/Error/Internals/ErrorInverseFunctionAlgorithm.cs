namespace MathForge.Numerical.Functions.Specials.Error.Internals;

/// <summary>
/// Specifies the algorithm used to evaluate the inverse error function.
/// </summary>
public enum ErrorInverseFunctionAlgorithm
{
	/// <summary>Automatically selects an evaluation algorithm.</summary>
	Auto,

	/// <summary>Uses the Winitzki approximation.</summary>
	Winitzki
}