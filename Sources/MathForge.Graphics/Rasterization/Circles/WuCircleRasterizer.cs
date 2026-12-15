using System.Numerics;
using MathForge.Geometry.Primitives;
using MathForge.Graphics.Colors;
using MathForge.Graphics.Drawings.Abstractions.Rasterizers;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Graphics.Drawings.Circles;

/// <summary>
/// Rasterizes antialiased circle outlines using
/// fractional pixel coverage and eightfold symmetry.
/// </summary>
public sealed class WuCircleRasterizer<TInput, TCoordinate, TCoverage> : ICircleRasterizer<TInput, TCoordinate, TCoverage>
	where TInput : IFloatingPointIeee754<TInput>
	where TCoordinate : IBinaryInteger<TCoordinate>, ISignedNumber<TCoordinate>
	where TCoverage : IFloatingPoint<TCoverage>
{
	private WuCircleRasterizer() { }

	public static WuCircleRasterizer<TInput, TCoordinate, TCoverage> Default { get; } = new();

	/// <inheritdoc />
	public IEnumerable<RasterPixel<TCoordinate, TCoverage>> Rasterize(Point2<TInput> center, TInput radius)
	{
		MathArgumentException.ThrowIfNotFinite(center.X);
		MathArgumentException.ThrowIfNotFinite(center.Y);
		MathArgumentException.ThrowIfNotFinite(radius);
		MathArgumentException.ThrowIfNegative(radius);

		var origin = new Point2<TCoordinate>(TCoordinate.CreateChecked(TInput.Round(center.X)), TCoordinate.CreateChecked(TInput.Round(center.Y)));

		if (TInput.IsZero(radius))
		{
			yield return new(origin.X, origin.Y, TCoverage.One);
			yield break;
		}

		var limit = TCoordinate.CreateChecked(TInput.Floor(radius / Roots<TInput>.SquareTwo));
		var pixels = new Dictionary<Point2<TCoordinate>, TCoverage>();

		for (var x = TCoordinate.Zero; ; x++)
		{
			var realX = TInput.CreateChecked(x);
			var ratio = realX / radius;

			var radicand =
				(TInput.One - ratio) *
				(TInput.One + ratio);

			var y = radius * TInput.Sqrt(
				TInput.Max(TInput.Zero, radicand));

			var floorY = TInput.Floor(y);
			var fraction = y - floorY;

			var yi = TCoordinate.CreateChecked(floorY);

			Plot(pixels, origin, x, yi, TCoverage.CreateChecked(TInput.One - fraction));

			if (!TInput.IsZero(fraction))
				Plot(pixels, origin, x, checked(yi + TCoordinate.One), TCoverage.CreateChecked(fraction));
			
			if (x == limit)
				break;
		}

		foreach (var (point, coverage) in pixels)
			yield return new(point.X, point.Y, coverage);
	}

	private static void Plot(Dictionary<Point2<TCoordinate>, TCoverage> pixels, Point2<TCoordinate> center, TCoordinate x, TCoordinate y, TCoverage coverage)
	{
		if (coverage <= TCoverage.Zero)
			return;

		foreach (var point in CircleSymmetry.Enumerate(center, x, y))
		{
			if (pixels.TryGetValue(point, out var previous))
				pixels[point] = TCoverage.Max(previous, coverage);
			else
				pixels.Add(point, coverage);
		}
	}
}