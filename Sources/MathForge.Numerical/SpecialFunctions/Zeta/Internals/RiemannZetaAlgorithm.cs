namespace MathForge.Numerical.SpecialFunctions.Zeta.Internals;

/// <summary>Selects a representation for evaluating the Riemann zeta function.</summary>
public enum RiemannZetaAlgorithm
{
	/// <summary>Chooses the algorithm based on the input.</summary>
	Auto,
	/// <summary>Uses Euler-Maclaurin summation to approximate the series tail.</summary>
	EulerMaclaurin,
	/// <summary>Uses the alternating Dirichlet eta series.</summary>
	DirichletEta,
	/// <summary>Uses the functional equation to reflect the argument.</summary>
	Reflection
}