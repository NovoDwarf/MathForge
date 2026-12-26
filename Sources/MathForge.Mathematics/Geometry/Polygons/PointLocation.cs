namespace MathForge.Geometry.Polygons;

/// <summary>
/// Specifies the location of a point relative to a polygon.
/// </summary>
public enum PointLocation : byte
{
	/// <summary>The point lies outside the region.</summary>
	Outside,
	/// <summary>The point lies in the interior.</summary>
	Inside,
	/// <summary>The point lies on the boundary.</summary>
	Boundary
}