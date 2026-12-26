namespace MathForge.Noise.Cellular;

/// <summary>Selects how distances to feature points are measured.</summary>
public enum CellularDistance
{
	/// <summary>Uses straight-line distance.</summary>
	Euclidean,
	/// <summary>Uses squared Euclidean distance without taking a square root.</summary>
	EuclideanSquared,
	/// <summary>Sums the absolute coordinate differences.</summary>
	Manhattan,
	/// <summary>Uses the largest absolute coordinate difference.</summary>
	Chebyshev
}