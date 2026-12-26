namespace MathForge.Geometry.Predicates;

/// <summary>
/// Specifies the orientation of an ordered sequence of points.
/// </summary>
public enum Orientation : sbyte
{
	/// <summary>The turn is clockwise.</summary>
	Clockwise = -1,
	/// <summary>The three points lie on one line.</summary>
	Collinear = 0,
	/// <summary>The turn is counterclockwise.</summary>
	CounterClockwise = 1
}