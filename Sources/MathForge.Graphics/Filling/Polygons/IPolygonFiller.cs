using System.Numerics;
using MathForge.Geometry.Primitives;
using MathForge.Graphics.Rasterization;

namespace MathForge.Graphics.Filling.Polygons;

/// <summary>
/// Represents an algorithm for rasterizing polygon interiors.
/// </summary>
public interface IPolygonFiller<TInput, TCoordinate, TCoverage>
	where TInput : INumber<TInput>
	where TCoordinate : IBinaryInteger<TCoordinate>
	where TCoverage : IFloatingPoint<TCoverage>
{
	/// <summary>Rasterizes the interior of a polygon.</summary>
	public IEnumerable<RasterPixel<TCoordinate, TCoverage>> Fill(IReadOnlyList<Point2<TInput>> polygon, Size2<TCoordinate> size);
}