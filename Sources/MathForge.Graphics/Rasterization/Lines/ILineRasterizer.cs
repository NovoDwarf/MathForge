using System.Numerics;
using MathForge.Geometry.Primitives;

namespace MathForge.Graphics.Rasterization.Lines;

/// <summary>Defines how a line segment is converted into covered pixels.</summary>
/// <typeparam name="TInput">Numeric type of the input coordinates.</typeparam>
/// <typeparam name="TCoordinate">Integer grid coordinate type.</typeparam>
/// <typeparam name="TCoverage">Floating-point type used for pixel coverage.</typeparam>
public interface ILineRasterizer<TInput, TCoordinate, TCoverage>
	where TInput : INumber<TInput>
	where TCoordinate : IBinaryInteger<TCoordinate>
	where TCoverage : IFloatingPoint<TCoverage>
{
	/// <summary>Produces the raster samples covered by the specified primitive.</summary>
	public IEnumerable<RasterPixel<TCoordinate, TCoverage>> Rasterize(Point2<TInput> start, Point2<TInput> end);
}