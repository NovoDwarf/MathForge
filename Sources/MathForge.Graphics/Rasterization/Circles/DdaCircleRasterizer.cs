using System.Numerics;
using MathForge.Geometry.Primitives;
using MathForge.Graphics.Colors;
using MathForge.Graphics.Drawings.Abstractions.Rasterizers;
using MathForge.Numerics.Exceptions;

namespace MathForge.Graphics.Drawings.Circles;

/// <summary>
/// Rasterizes circle outlines using angular sampling.
/// </summary>
public sealed class DdaCircleRasterizer<TInput, TCoordinate, TCoverage> : ICircleRasterizer<TInput, TCoordinate, TCoverage>
	where TInput : IFloatingPointIeee754<TInput>
	where TCoordinate : IBinaryInteger<TCoordinate>
	where TCoverage : IFloatingPoint<TCoverage>
{
	private DdaCircleRasterizer() { }

	public static DdaCircleRasterizer<TInput, TCoordinate, TCoverage> Default { get; } = new();

	/// <inheritdoc />
	public IEnumerable<RasterPixel<TCoordinate, TCoverage>> Rasterize(Point2<TInput> center, TInput radius)
	{
		MathArgumentException.ThrowIfNotFinite(center.X);
		MathArgumentException.ThrowIfNotFinite(center.Y);
		MathArgumentException.ThrowIfNotFinite(radius);
		MathArgumentException.ThrowIfNegative(radius);

		if (TInput.IsZero(radius))
		{
			yield return new RasterPixel<TCoordinate, TCoverage>(TCoordinate.CreateChecked(TInput.Round(center.X)), TCoordinate.CreateChecked(TInput.Round(center.Y)), TCoverage.One);
			yield break;
		}

		var circumference = TInput.Tau * radius;
		var steps = Math.Max(1L, long.CreateChecked(TInput.Ceiling(circumference)));
		var dt = TInput.Tau / TInput.CreateChecked(steps);
		var visited = new HashSet<Point2<TCoordinate>>();

		for (long i = 0; i < steps; i++)
		{
			var angle = TInput.CreateChecked(i) * dt;
			var (sin, cos) = TInput.SinCos(angle);

			var x = TInput.FusedMultiplyAdd(radius, cos, center.X);
			var y = TInput.FusedMultiplyAdd(radius, sin, center.Y);

			var point = new Point2<TCoordinate>(TCoordinate.CreateChecked(TInput.Round(x)), TCoordinate.CreateChecked(TInput.Round(y)));

			if (visited.Add(point))
				yield return new RasterPixel<TCoordinate, TCoverage>(point.X, point.Y, TCoverage.One);
		}
	}
}