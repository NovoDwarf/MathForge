using MathForge.Numerics;
using MathForge.Numerics.Exceptions;
using System.Numerics;
using MathForge.Geometry.Clipping;
using MathForge.Geometry.Primitives;

namespace MathForge.Geometry.Polygons;

/// <summary>
/// Provides point-in-polygon classification algorithms.
/// </summary>
public static class PointInPolygon
{
	/// <summary>
	/// Classifies a point using the even-odd rule.
	/// </summary>
	[Pure]
	public static PointLocation Classify<T>(
		Point2<T> point,
		IReadOnlyList<Point2<T>> polygon)
		where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNull(polygon);

		if (polygon.Count == 0)
			return PointLocation.Outside;

		var inside = false;
		var previous = polygon[^1];

		foreach (var current in polygon)
		{
			if (IsOnSegment(point, previous, current))
				return PointLocation.Boundary;

			var crosses =
				(NumericUtils.GreaterThan(previous.Y, point.Y)) !=
				(NumericUtils.GreaterThan(current.Y, point.Y));

			if (crosses)
			{
				var t = ClippingMath.IntersectionParameter(
					previous.Y,
					current.Y,
					point.Y);

				var x = T.Lerp(previous.X, current.X, t);

				if (NumericUtils.LessThan(point.X, x))
					inside = !inside;
			}

			previous = current;
		}

		return inside
			? PointLocation.Inside
			: PointLocation.Outside;
	}

	/// <summary>
	/// Determines whether a point belongs to a closed polygon.
	/// </summary>
	[Pure]
	public static bool Contains<T>(
		Point2<T> point,
		IReadOnlyList<Point2<T>> polygon)
		where T : IFloatingPointIeee754<T>
		=> Classify(point, polygon) != PointLocation.Outside;

	private static bool IsOnSegment<T>(
		Point2<T> point,
		Point2<T> start,
		Point2<T> end)
		where T : IFloatingPointIeee754<T>
	{
		if (NumericUtils.LessThan(point.X, T.Min(start.X, end.X)) ||
		    NumericUtils.GreaterThan(point.X, T.Max(start.X, end.X)) ||
		    NumericUtils.LessThan(point.Y, T.Min(start.Y, end.Y)) ||
		    NumericUtils.GreaterThan(point.Y, T.Max(start.Y, end.Y)))
		{
			return false;
		}

		var dx = end.X - start.X;
		var dy = end.Y - start.Y;

		var px = point.X - start.X;
		var py = point.Y - start.Y;

		return T.IsZero(dx * py - dy * px);
	}
}