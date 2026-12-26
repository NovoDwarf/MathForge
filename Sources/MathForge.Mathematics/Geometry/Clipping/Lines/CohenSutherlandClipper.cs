using System.Numerics;
using MathForge.Geometry.Primitives;
using MathForge.Numerics;

namespace MathForge.Geometry.Clipping.Lines;

/// <summary>
/// Clips line segments against a rectangular region
/// using the Cohen–Sutherland algorithm.
/// </summary>
public sealed class CohenSutherlandClipper<T> : ILineClipper<T>
	where T : IFloatingPointIeee754<T>
{
	/// <summary>Sets the rectangle used to clip line segments.</summary>
	public CohenSutherlandClipper(Rect2<T> rect)
	{
		ClippingMath.ValidateRectangle(rect);
		Rect = rect;
	}

	/// <summary>The rectangular clipping region.</summary>
	public Rect2<T> Rect { get; }

	/// <inheritdoc />
	[Pure]
	public bool TryClip( Segment2<T> line, out Segment2<T> clipped)
	{
		clipped = default;

		var start = line.Start;
		var end = line.End;

		if (!ClippingMath.IsFinite(start) || !ClippingMath.IsFinite(end))
			return false;
		
		var code0 = ComputeOutCode(start);
		var code1 = ComputeOutCode(end);

		while (true)
		{
			if ((code0 | code1) == OutCode.Inside)
			{
				clipped = new Segment2<T>(start, end);
				return true;
			}

			if ((code0 & code1) != OutCode.Inside)
				return false;

			var replaceStart = code0 != OutCode.Inside;
			var code = replaceStart ? code0 : code1;

			// Use the original segment to avoid accumulating rounding errors at the second boundary.
			var a = replaceStart ? line.Start : line.End;
			var b = replaceStart ? line.End : line.Start;

			T x;
			T y;

			if ((code & OutCode.Top) != OutCode.Inside)
			{
				y = Rect.MaxY;
				var t = ClippingMath.IntersectionParameter(a.Y, b.Y, y);
				x = T.Lerp(a.X, b.X, t);
			}
			else if ((code & OutCode.Bottom) != OutCode.Inside)
			{
				y = Rect.MinY;
				var t = ClippingMath.IntersectionParameter(a.Y, b.Y, y);
				x = T.Lerp(a.X, b.X, t);
			}
			else if ((code & OutCode.Right) != OutCode.Inside)
			{
				x = Rect.MaxX;
				var t = ClippingMath.IntersectionParameter(a.X, b.X, x);
				y = T.Lerp(a.Y, b.Y, t);
			}
			else
			{
				x = Rect.MinX;
				var t = ClippingMath.IntersectionParameter(a.X, b.X, x);
				y = T.Lerp(a.Y, b.Y, t);
			}

			var intersection = new Point2<T>(x, y);

			if (!ClippingMath.IsFinite(intersection))
				return false;

			var newCode = ComputeOutCode(intersection);

			if (newCode == code)
				return false;

			if (replaceStart)
			{
				start = intersection;
				code0 = newCode;
			}
			else
			{
				end = intersection;
				code1 = newCode;
			}
		}
	}

	private OutCode ComputeOutCode(Point2<T> point)
	{
		var code = OutCode.Inside;

		if (NumericUtils.LessThan(point.X, Rect.MinX))
			code |= OutCode.Left;
		else if (NumericUtils.GreaterThan(point.X, Rect.MaxX))
			code |= OutCode.Right;

		if (NumericUtils.LessThan(point.Y, Rect.MinY))
			code |= OutCode.Bottom;
		else if (NumericUtils.GreaterThan(point.Y, Rect.MaxY))
			code |= OutCode.Top;

		return code;
	}
}