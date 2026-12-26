using System.Numerics;
using MathForge.Geometry.Primitives;
using MathForge.Graphics.Rasterization;
using MathForge.Numerics.Exceptions;

namespace MathForge.Graphics.Filling.Seeds;

/// <summary>
/// Fills connected raster regions using horizontal spans.
/// </summary>
public sealed class SpanFiller<TCoordinate, TCoverage> : ISeedFiller<TCoordinate, TCoverage>
	where TCoordinate : IBinaryInteger<TCoordinate>, ISignedNumber<TCoordinate>
	where TCoverage : IFloatingPoint<TCoverage>
{
	/// <summary>Sets the connectivity between successive scanlines.</summary>
	public SpanFiller(RasterConnectivity connectivity = RasterConnectivity.Eight)
	{
		MathGuard.ThrowIfNotDefined(connectivity, MathGuardExceptionKind.OutOfRangeDefault, nameof(connectivity), null);

		Connectivity = connectivity;
	}

	/// <summary>Gets the shared default implementation.</summary>
	public static SpanFiller<TCoordinate, TCoverage> Default { get; } = new();

	/// <summary>The raster connectivity.</summary>
	public RasterConnectivity Connectivity { get; }

	/// <inheritdoc />
	public IEnumerable<RasterPixel<TCoordinate, TCoverage>> Fill(Point2<TCoordinate> seed, Size2<TCoordinate> size, Func<TCoordinate, TCoordinate, bool> isTarget)
	{
		MathGuard.ThrowIfNull(isTarget);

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

				yield return new(xi, y, TCoverage.One);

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

		yield break;

		void ScanRow(TCoordinate y, TCoordinate left, TCoordinate right)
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