using System.Numerics;
using MathForge.Geometry.Primitives;
using MathForge.Graphics.Colors;

namespace MathForge.Graphics.Drawings.Abstractions.Fillers;

/// <summary>
/// Represents a seed-based raster filling algorithm.
/// </summary>
public interface ISeedFiller<TCoordinate, TCoverage>
	where TCoordinate : IBinaryInteger<TCoordinate>
	where TCoverage : IFloatingPoint<TCoverage>
{
	/// <summary>
	/// Fills a connected region starting from the specified seed.
	/// </summary>
	public IEnumerable<RasterPixel<TCoordinate, TCoverage>> Fill(Point2<TCoordinate> seed, Size2<TCoordinate> size, Func<TCoordinate, TCoordinate, bool> isTarget);
}