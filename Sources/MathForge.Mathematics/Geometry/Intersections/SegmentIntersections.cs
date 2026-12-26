using System.Numerics;
using MathForge.Geometry.Clipping;
using MathForge.Geometry.Primitives;
using MathForge.Numerics;

namespace MathForge.Geometry.Intersections;

/// <summary>
/// Provides segment intersection algorithms.
/// </summary>
public static class SegmentIntersections
{
	/// <summary>
	/// Attempts to find a proper intersection between two segments.
	/// </summary>
	/// <remarks>
	/// Endpoint contacts and collinear overlaps are excluded.
	/// </remarks>
	[Pure]
	public static bool TryCross<T>(
		Segment2<T> first,
		Segment2<T> second,
		out SegmentCrossing<T> crossing)
		where T : IFloatingPointIeee754<T>
	{
		crossing = default;

		var p = first.Start;
		var q = second.Start;

		var rx = first.End.X - p.X;
		var ry = first.End.Y - p.Y;

		var sx = second.End.X - q.X;
		var sy = second.End.Y - q.Y;

		var dx = q.X - p.X;
		var dy = q.Y - p.Y;

		var determinant = Cross(rx, ry, sx, sy);

		if (!T.IsFinite(determinant) ||
		    T.IsZero(determinant))
		{
			return false;
		}

		var t = Cross(dx, dy, sx, sy) / determinant;
		var u = Cross(dx, dy, rx, ry) / determinant;

		if (!T.IsFinite(t) || !T.IsFinite(u))
			return false;

		if (NumericUtils.LessThanOrEqual(t, T.Zero) || NumericUtils.GreaterThanOrEqual(t, T.One) ||
		    NumericUtils.LessThanOrEqual(u, T.Zero) || NumericUtils.GreaterThanOrEqual(u, T.One))
		{
			return false;
		}

		var position = ClippingMath.Interpolate(
			first.Start,
			first.End,
			t);

		crossing = new SegmentCrossing<T>(position, t, u);

		return true;
	}

	private static T Cross<T>(T ax, T ay, T bx, T by)
		where T : IFloatingPointIeee754<T>
		=> ax * by - ay * bx;
}
