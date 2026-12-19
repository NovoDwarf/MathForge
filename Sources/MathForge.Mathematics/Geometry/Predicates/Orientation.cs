namespace MathForge.Geometry.Predicates;

/// <summary>
/// Specifies the orientation of an ordered sequence of points.
/// </summary>
public enum Orientation : sbyte
{
	Clockwise = -1,
	Collinear = 0,
	CounterClockwise = 1
}