using System.Numerics;
using MathForge.Geometry.Primitives;

namespace MathForge.Graphics.Drawings.Abstractions.Clippers;

/// <summary>
/// Represents an algorithm for clipping polygons.
/// </summary>
public interface IPolygonClipper<T> where T : INumber<T>
{
	/// <summary>
	/// Clips a polygon against a rectangular region.
	/// </summary>
	public IEnumerable<IReadOnlyList<Point2<T>>> Clip(IReadOnlyList<Point2<T>> polygon, Rect2<T> clipRegion);
}