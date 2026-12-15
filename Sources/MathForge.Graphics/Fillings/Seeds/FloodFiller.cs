using System.Numerics;
using MathForge.Geometry.Primitives;
using MathForge.Graphics.Colors;
using MathForge.Graphics.Drawings.Abstractions.Fillers;
using MathForge.Graphics.Drawings.Entities;
using MathForge.Topology;

namespace MathForge.Graphics.Drawings.Fillers;

/// <summary>
/// Fills connected raster regions using breadth-first traversal.
/// </summary>
public sealed class FloodFiller<TCoordinate, TCoverage> : ISeedFiller<TCoordinate, TCoverage>
	where TCoordinate : IBinaryInteger<TCoordinate>, ISignedNumber<TCoordinate>
	where TCoverage : IFloatingPoint<TCoverage>
{
	public FloodFiller(INeighborhood2D<TCoordinate> neighborhood)
	{
		ArgumentNullException.ThrowIfNull(neighborhood);

		Neighborhood = neighborhood;
	}

	public static FloodFiller<TCoordinate, TCoverage> Default { get; } = new(Neighborhoods.Moore<TCoordinate>());

	/// <summary>The neighborhood defining raster connectivity.</summary>
	public INeighborhood2D<TCoordinate> Neighborhood { get; }

	/// <inheritdoc />
	public IEnumerable<RasterPixel<TCoordinate, TCoverage>> Fill(Point2<TCoordinate> seed, Size2<TCoordinate> size, Func<TCoordinate, TCoordinate, bool> isTarget)
	{
		ArgumentNullException.ThrowIfNull(isTarget);

		var visited = new RasterMask<TCoordinate>(size);

		if (!visited.Contains(seed.X, seed.Y))
			yield break;

		if (!isTarget(seed.X, seed.Y))
			yield break;

		var queue = new Queue<Point2<TCoordinate>>();
		var offsets = Neighborhood.Offsets2D.ToArray();

		visited.TryMark(seed.X, seed.Y);
		queue.Enqueue(seed);

		while (queue.TryDequeue(out var point))
		{
			yield return new(point.X, point.Y, TCoverage.One);

			foreach (var offset in offsets)
			{
				var x = point.X + offset.X;
				var y = point.Y + offset.Y;

				if (!visited.Contains(x, y))
					continue;

				if (!visited.TryMark(x, y))
					continue;

				if (!isTarget(x, y))
					continue;

				queue.Enqueue(new Point2<TCoordinate>(x, y));
			}
		}
	}
}