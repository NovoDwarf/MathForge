using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Geometry.Primitives;

namespace MathForge.Graphics.Rasterization.Lines;

/// <summary>Rasterizes line segments using incremental digital differential analysis.</summary>
/// <typeparam name="TInput">Numeric type of the input coordinates.</typeparam>
/// <typeparam name="TCoordinate">Integer grid coordinate type.</typeparam>
/// <typeparam name="TCoverage">Floating-point type used for pixel coverage.</typeparam>
public sealed class DdaLineRasterizer<TInput, TCoordinate, TCoverage> : ILineRasterizer<TInput, TCoordinate, TCoverage>
	where TInput : IFloatingPoint<TInput>
	where TCoordinate : IBinaryInteger<TCoordinate>
	where TCoverage : IFloatingPoint<TCoverage>
{
	/// <summary>Produces the raster samples covered by the specified primitive.</summary>
	public IEnumerable<RasterPixel<TCoordinate, TCoverage>> Rasterize(Point2<TInput> start, Point2<TInput> end)
	{
		var dx = end.X - start.X;
		var dy = end.Y - start.Y;

		var steps = long.CreateChecked(TInput.Ceiling(TInput.Max(TInput.Abs(dx), TInput.Abs(dy))));

		if (steps == 0)
		{
			yield return CreatePixel(start.X, start.Y);
			yield break;
		}

		var divisor = TInput.CreateChecked(steps);

		var xIncrement = dx / divisor;
		var yIncrement = dy / divisor;

		var x = start.X;
		var y = start.Y;

		for (long i = 0; i < steps; i++)
		{
			yield return CreatePixel(x, y);

			x += xIncrement;
			y += yIncrement;
		}

		yield return CreatePixel(end.X, end.Y);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static RasterPixel<TCoordinate, TCoverage> CreatePixel(TInput x, TInput y) 
		=> new(TCoordinate.CreateChecked(TInput.Round(x)), TCoordinate.CreateChecked(TInput.Round(y)), TCoverage.One);
}