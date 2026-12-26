using System.Numerics;
using MathForge.LinearAlgebra.Vectors;
using MathForge.Numerics;

namespace MathForge.Geometry.Primitives;

/// <summary>
/// Represents a closed two-dimensional half-plane.
/// </summary>
/// <remarks>
/// A point belongs to the half-plane when
/// its signed distance numerator is non-positive.
/// </remarks>
public readonly record struct HalfPlane2<T>(Point2<T> Point, Vector2<T> Normal) where T : INumber<T>
{
	/// <summary>
	/// Evaluates the signed half-plane expression.
	/// </summary>
	[Pure]
	public T Evaluate(Point2<T> point) 
		=> (point.X - Point.X) * Normal.X + (point.Y - Point.Y) * Normal.Y;

	/// <summary>
	/// Determines whether a point belongs to the half-plane.
	/// </summary>
	[Pure]
	public bool Contains(Point2<T> point) 
		=> NumericUtils.LessThanOrEqual(Evaluate(point), T.Zero);
}