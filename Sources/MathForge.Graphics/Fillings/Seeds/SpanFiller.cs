using System.Numerics;
using MathForge.LinearAlgebra.Vectors;
using MathForge.Geometry.Primitives;
using MathForge.Graphics.Colors;
using MathForge.Graphics.Drawings.Abstractions.Fillers;
using MathForge.Graphics.Drawings.Entities;
using Float3 = MathForge.LinearAlgebra.Vectors.Float3;

namespace MathForge.Graphics.Drawings.Fillers;

/// <summary>
/// Specifies the connectivity of a two-dimensional raster.
/// </summary>
public enum RasterConnectivity
{
	/// <summary>Connects orthogonally adjacent cells.</summary>
	Four = 4,

	/// <summary>Connects orthogonally and diagonally adjacent cells.</summary>
	Eight = 8
}

/// <summary>
/// Fills connected raster regions using horizontal spans.
/// </summary>
public sealed class SpanFiller<TCoordinate, TCoverage> : ISeedFiller<TCoordinate, TCoverage>
	where TCoordinate : IBinaryInteger<TCoordinate>, ISignedNumber<TCoordinate>
	where TCoverage : IFloatingPoint<TCoverage>
{
	public SpanFiller(RasterConnectivity connectivity = RasterConnectivity.Eight)
	{
		if (connectivity is not RasterConnectivity.Four and not RasterConnectivity.Eight)
			throw new ArgumentOutOfRangeException(nameof(connectivity));

		Connectivity = connectivity;
	}

	public static SpanFiller<TCoordinate, TCoverage> Default { get; } = new();

	/// <summary>The raster connectivity.</summary>
	public RasterConnectivity Connectivity { get; }

	/// <inheritdoc />
	public IEnumerable<RasterPixel<TCoordinate, TCoverage>> Fill(Point2<TCoordinate> seed, Size2<TCoordinate> size, Func<TCoordinate, TCoordinate, bool> isTarget)
	{
		ArgumentNullException.ThrowIfNull(isTarget);

		var visited = new RasterMask<TCoordinate>(size);

		if (!visited.Contains(seed.X, seed.Y))
			yield break;

		var stack = new Stack<Point2<TCoordinate>>();

		stack.Push(seed);

		var one = TCoordinate.One;

		bool IsAvailable(TCoordinate x, TCoordinate y)
		{
			if (!visited.Contains(x, y))
				return false;

			if (visited[x, y])
				return false;

			if (isTarget(x, y))
				return true;

			visited[x, y] = true;

			return false;
		}

		while (stack.TryPop(out var point))
		{
			var x = point.X;
			var y = point.Y;

			if (!IsAvailable(x, y))
				continue;

			var left = x;
			var right = x;

			while (left > TCoordinate.Zero &&
			       IsAvailable(left - one, y))
			{
				left -= one;
			}

			while (right < size.Width - one &&
			       IsAvailable(right + one, y))
			{
				right += one;
			}

			for (var xi = left; ; xi += one)
			{
				visited[xi, y] = true;

				yield return new(
					xi,
					y,
					TCoverage.One);

				if (xi == right)
					break;
			}

			var scanLeft = left;
			var scanRight = right;

			if (Connectivity == RasterConnectivity.Eight)
			{
				if (scanLeft > TCoordinate.Zero)
					scanLeft -= one;

				if (scanRight < size.Width - one)
					scanRight += one;
			}

			if (y > TCoordinate.Zero)
				ScanRow(y - one, scanLeft, scanRight);

			if (y < size.Height - one)
				ScanRow(y + one, scanLeft, scanRight);
		}

		void ScanRow(
			TCoordinate y,
			TCoordinate left,
			TCoordinate right)
		{
			var insideSpan = false;

			for (var x = left; ; x += one)
			{
				if (IsAvailable(x, y))
				{
					if (!insideSpan)
					{
						stack.Push(new Point2<TCoordinate>(x, y));

						insideSpan = true;
					}
				}
				else
				{
					insideSpan = false;
				}

				if (x == right)
					break;
			}
		}
	}
}