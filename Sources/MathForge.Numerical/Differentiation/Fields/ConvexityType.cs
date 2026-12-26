namespace MathForge.Numerical.Differentiation.Fields;

/// <summary>Selects the surface curvature component to evaluate.</summary>
public enum ConvexityType
{
	/// <summary>Combines curvature contributions across both surface axes.</summary>
	Total = 0,
	/// <summary>Measures the curvature of a horizontal contour.</summary>
	Plan = 1,
	/// <summary>Measures curvature along the direction of steepest slope.</summary>
	Profile = 2,
	/// <summary>Measures curvature in the direction tangent to a contour.</summary>
	Tangent = 3
}