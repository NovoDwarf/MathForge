namespace MathForge.Numerical.Combinatorics.Internals;

/// <summary>Selects the evaluation strategy for the factorial.</summary>
public enum FactorialAlgorithm
{
	/// <summary>Chooses the algorithm based on the input.</summary>
	Auto,
	/// <summary>Forms the product directly by successive multiplication.</summary>
	Iterative,
	/// <summary>Uses Stirling's approximation for the factorial.</summary>
	Stirling
}