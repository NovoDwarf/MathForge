namespace MathForge.Sampling.Algorithms.Transforms;

/// <summary>Selects the transformation used to produce a pair of standard normal samples.</summary>
public enum BoxMullerAlgorithm
{
	/// <summary>Chooses the algorithm based on the input.</summary>
	Auto,
	/// <summary>Uses the trigonometric form of the Box-Muller transform.</summary>
	Direct,
	/// <summary>Uses rejection sampling in the unit disk to avoid trigonometric functions.</summary>
	Polar
}