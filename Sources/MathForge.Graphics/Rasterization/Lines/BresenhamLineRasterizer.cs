using System.Numerics;
using MathForge.Geometry.Primitives;

namespace MathForge.Graphics.Rasterization.Lines;

/// <summary>Rasterizes line segments using Bresenham error accumulation.</summary>
/// <typeparam name="TInput">Numeric type of the input coordinates.</typeparam>
/// <typeparam name="TCoordinate">Integer grid coordinate type.</typeparam>
/// <typeparam name="TCoverage">Floating-point type used for pixel coverage.</typeparam>
public sealed class BresenhamLineRasterizer<TInput, TCoordinate, TCoverage> : ILineRasterizer<TInput, TCoordinate, TCoverage>
	where TInput : IFloatingPoint<TInput>
	where TCoordinate : IBinaryInteger<TCoordinate>, ISignedNumber<TCoordinate>
	where TCoverage : IFloatingPoint<TCoverage>
{
	/// <summary>Produces the raster samples covered by the specified primitive.</summary>
	public IEnumerable<RasterPixel<TCoordinate, TCoverage>> Rasterize(
		Point2<TInput> start,
		Point2<TInput> end)
	{
		var x0 = TCoordinate.CreateChecked(TInput.Round(start.X));
		var y0 = TCoordinate.CreateChecked(TInput.Round(start.Y));

		var x1 = TCoordinate.CreateChecked(TInput.Round(end.X));
		var y1 = TCoordinate.CreateChecked(TInput.Round(end.Y));

		var dx = TCoordinate.Abs(checked(x1 - x0));
		var dy = TCoordinate.Abs(checked(y1 - y0));

		var sx = x0 < x1 ? TCoordinate.One : -TCoordinate.One;
		var sy = y0 < y1 ? TCoordinate.One : -TCoordinate.One;

		var error = dx - dy;

		while (true)
		{
			yield return new RasterPixel<TCoordinate, TCoverage>(x0, y0, TCoverage.One);

			if (x0 == x1 && y0 == y1)
				yield break;

			var e2 = checked(error + error);

			if (e2 > -dy)
			{
				error = checked(error - dy);
				x0 += sx;
			}

			if (e2 < dx)
			{
				error = checked(error + dx);
				y0 += sy;
			}
		}
	}
}