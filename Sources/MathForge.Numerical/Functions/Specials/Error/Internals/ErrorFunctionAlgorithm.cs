namespace MathForge.Numerical.Functions.Specials.Error.Internals;

/// <summary>
/// Specifies the algorithm used to evaluate the error function.
/// </summary>
public enum ErrorFunctionAlgorithm
{
	/// <summary>Automatically selects an evaluation algorithm.</summary>
	Auto,

	/// <summary>Uses the Abramowitz–Stegun approximation.</summary>
	AbramowitzStegun,

	/// <summary>Uses the regularized incomplete gamma function.</summary>
	RegularizedGamma
}