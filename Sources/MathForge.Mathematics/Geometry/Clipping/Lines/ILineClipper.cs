using System.Numerics;
using MathForge.Geometry.Primitives;

namespace MathForge.Graphics.Drawings.Abstractions.Clippers;

/// <summary>
/// Represents an algorithm for clipping line segments.
/// </summary>
public interface ILineClipper<T> where T : INumber<T>
{
	/// <summary>
	/// Attempts to clip a line segment against the clipping region.
	/// </summary>
	public bool TryClip(Segment2<T> line, out Segment2<T> clipped);
}