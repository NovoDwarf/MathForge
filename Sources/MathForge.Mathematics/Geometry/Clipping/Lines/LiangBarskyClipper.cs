using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Geometry.Primitives;
using MathForge.Numerics;

namespace MathForge.Geometry.Clipping.Lines;

/// <summary>
/// Clips line segments against a rectangular region
/// using parametric interval clipping.
/// </summary>
public sealed class LiangBarskyClipper<T> : ILineClipper<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Sets the rectangle used to clip line segments.</summary>
	public LiangBarskyClipper(Rect2<T> rect)
	{
		ClippingMath.ValidateRectangle(rect);
		Rect = rect;
	}

	/// <summary>The rectangular clipping region.</summary>
	public Rect2<T> Rect { get; }

	/// <inheritdoc />
	[Pure]
	public bool TryClip(Segment2<T> line, out Segment2<T> clipped)
	{
		clipped = default;

		var start = line.Start;
		var end = line.End;

		if (!ClippingMath.IsFinite(start) || !ClippingMath.IsFinite(end))
			return false;
		
		var enter = T.Zero;
		var leave = T.One;

		if (!ClipBoundary(start.X, end.X, Rect.MinX, true, ref enter, ref leave) ||
		    !ClipBoundary(start.X, end.X, Rect.MaxX, false, ref enter, ref leave) ||
		    !ClipBoundary(start.Y, end.Y, Rect.MinY, true, ref enter, ref leave) ||
		    !ClipBoundary(start.Y, end.Y, Rect.MaxY, false, ref enter, ref leave))
		{
			return false;
		}

		var clippedStart = ClippingMath.Interpolate(start, end, enter);
		var clippedEnd = ClippingMath.Interpolate(start, end, leave);

		if (!ClippingMath.IsFinite(clippedStart) || !ClippingMath.IsFinite(clippedEnd))
			return false;
		
		clipped = new Segment2<T>(ClippingMath.Clamp(clippedStart, Rect), ClippingMath.Clamp(clippedEnd, Rect));

		return true;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static bool ClipBoundary(T start, T end, T boundary, bool lowerBound, ref T enter, ref T leave)
	{
		var startInside = lowerBound ? NumericUtils.GreaterThanOrEqual(start, boundary) : NumericUtils.LessThanOrEqual(start, boundary);
		var endInside = lowerBound ? NumericUtils.GreaterThanOrEqual(end, boundary) : NumericUtils.LessThanOrEqual(end, boundary);

		switch (startInside)
		{
			case true when endInside: return true;
			case false when !endInside: return false;
		}

		var t = ClippingMath.IntersectionParameter(start, end, boundary);

		if (!T.IsFinite(t))
			return false;

		if (!startInside)
			enter = T.Max(enter, t);
		else
			leave = T.Min(leave, t);

		return NumericUtils.LessThanOrEqual(enter, leave);
	}
}