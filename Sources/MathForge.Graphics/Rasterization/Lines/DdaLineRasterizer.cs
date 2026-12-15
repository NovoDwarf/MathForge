using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Geometry.Primitives;
using MathForge.Graphics.Colors;
using MathForge.Graphics.Drawings.Abstractions.Rasterizers;

namespace MathForge.Graphics.Drawings.Lines;

public sealed class DdaLineRasterizer<TInput, TCoordinate, TCoverage> : ILineRasterizer<TInput, TCoordinate, TCoverage>
	where TInput : IFloatingPoint<TInput>
	where TCoordinate : IBinaryInteger<TCoordinate>
	where TCoverage : IFloatingPoint<TCoverage>
{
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