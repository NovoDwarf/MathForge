using System.Numerics;
using MathForge.Geometry.Primitives;
using MathForge.Graphics.Colors;

namespace MathForge.Graphics.Drawings.Abstractions.Rasterizers;

/// <summary>
/// Represents an algorithm for rasterizing circle outlines.
/// </summary>
/// <typeparam name="TInput">The input coordinate type.</typeparam>
/// <typeparam name="TCoordinate">The raster coordinate type.</typeparam>
/// <typeparam name="TCoverage">The pixel coverage type.</typeparam>
public interface ICircleRasterizer<TInput, TCoordinate, TCoverage>
	where TInput : INumber<TInput>
	where TCoordinate : IBinaryInteger<TCoordinate>
	where TCoverage : IFloatingPoint<TCoverage>
{
	/// <summary>Rasterizes a circle outline.</summary>
	public IEnumerable<RasterPixel<TCoordinate, TCoverage>> Rasterize(Point2<TInput> center, TInput radius);
}