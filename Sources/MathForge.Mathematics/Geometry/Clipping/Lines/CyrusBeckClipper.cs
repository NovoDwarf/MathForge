using System.Numerics;
using MathForge.Geometry.Primitives;
using MathForge.LinearAlgebra.Vectors;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Geometry.Clipping.Lines;

/// <summary>
/// Clips line segments against a convex region
/// defined by a collection of half-planes.
/// </summary>
public sealed class CyrusBeckClipper<T> : ILineClipper<T> where T : IFloatingPointIeee754<T>
{
	private readonly HalfPlane2<T>[] _boundaries;

	/// <summary>Sets the rectangle used to clip line segments.</summary>
	public CyrusBeckClipper(Rect2<T> rect) : this(CreateBoundaries(rect)) { }
	
	/// <summary>Defines the convex clipping region by its bounding half-planes.</summary>
	public CyrusBeckClipper(IEnumerable<HalfPlane2<T>> boundaries)
	{
		MathGuard.ThrowIfNull(boundaries);

		_boundaries = boundaries.ToArray();

		foreach (var boundary in _boundaries)
		{
			MathGuard.ThrowIfNotFinite(boundary.Point.X, MathGuardExceptionKind.Argument, nameof(boundaries), "Half-plane coordinates must be finite.");
			MathGuard.ThrowIfNotFinite(boundary.Point.Y, MathGuardExceptionKind.Argument, nameof(boundaries), "Half-plane coordinates must be finite.");
			MathGuard.ThrowIfNotFinite(boundary.Normal.X, MathGuardExceptionKind.Argument, nameof(boundaries), "Half-plane coordinates must be finite.");
			MathGuard.ThrowIfNotFinite(boundary.Normal.Y, MathGuardExceptionKind.Argument, nameof(boundaries), "Half-plane coordinates must be finite.");
			MathGuard.ThrowIfArgumentInvalid(T.IsZero(boundary.Normal.X) && T.IsZero(boundary.Normal.Y), nameof(boundaries), "Half-plane normals must be non-zero.");
		}
	}
	
	/// <summary>The clipping half-planes.</summary>
	public ReadOnlySpan<HalfPlane2<T>> Boundaries => _boundaries;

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

		foreach (var boundary in _boundaries)
		{
			var first = boundary.Evaluate(start);
			var second = boundary.Evaluate(end);

			if (!T.IsFinite(first) || !T.IsFinite(second))
				return false;

			var startInside = NumericUtils.LessThanOrEqual(first, T.Zero);
			var endInside = NumericUtils.LessThanOrEqual(second, T.Zero);

			switch (startInside)
			{
				case true when endInside: continue;
				case false when !endInside: return false;
			}

			var t = ClippingMath.IntersectionParameter(first, second, T.Zero);

			if (!T.IsFinite(t))
				return false;

			if (!startInside)
				enter = T.Max(enter, t);
			else
				leave = T.Min(leave, t);

			if (NumericUtils.GreaterThan(enter, leave))
				return false;
		}

		var clippedStart = ClippingMath.Interpolate(start, end, enter);
		var clippedEnd = ClippingMath.Interpolate(start, end, leave);

		if (!ClippingMath.IsFinite(clippedStart) || !ClippingMath.IsFinite(clippedEnd))
			return false;
		
		clipped = new Segment2<T>(clippedStart, clippedEnd);

		return true;
	}

	private static HalfPlane2<T>[] CreateBoundaries(Rect2<T> rect)
	{
		ClippingMath.ValidateRectangle(rect);

		return
		[
			new HalfPlane2<T>(new Point2<T>(rect.MinX, T.Zero), new Vector2<T>(-T.One, T.Zero)),
			new HalfPlane2<T>(new Point2<T>(rect.MaxX, T.Zero), new Vector2<T>(T.One, T.Zero)),
			new HalfPlane2<T>(new Point2<T>(T.Zero, rect.MinY), new Vector2<T>(T.Zero, -T.One)),
			new HalfPlane2<T>(new Point2<T>(T.Zero, rect.MaxY), new Vector2<T>(T.Zero, T.One))
		];
	}
}