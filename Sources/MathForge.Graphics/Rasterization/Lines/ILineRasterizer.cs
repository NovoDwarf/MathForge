using System.Numerics;
using MathForge.Geometry.Primitives;

namespace MathForge.Graphics.Rasterization.Lines;

public interface ILineRasterizer<TInput, TCoordinate, TCoverage>
	where TInput : INumber<TInput>
	where TCoordinate : IBinaryInteger<TCoordinate>
	where TCoverage : IFloatingPoint<TCoverage>
{
	public IEnumerable<RasterPixel<TCoordinate, TCoverage>> Rasterize(Point2<TInput> start, Point2<TInput> end);
}