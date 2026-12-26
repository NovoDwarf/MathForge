using System.Numerics;
using MathForge.Geometry.Primitives;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Geometry.Clipping.Polygons;

/// <summary>
/// Clips polygon contours against a rectangular region
/// using the Sutherland-Hodgman algorithm.
/// </summary>
public sealed class SutherlandHodgmanClipper<T> : IPolygonClipper<T> where T : IFloatingPointIeee754<T>
{
	private SutherlandHodgmanClipper() { }

	/// <summary>Gets the shared default implementation.</summary>
	public static SutherlandHodgmanClipper<T> Default { get; } = new();

	/// <inheritdoc />
	public IEnumerable<IReadOnlyList<Point2<T>>> Clip(IReadOnlyList<Point2<T>> polygon, Rect2<T> clipRegion)
	{
		var result = ClipContour(polygon, clipRegion);

		if (result.Count >= 3)
			yield return result;
	}

	/// <summary>
	/// Clips a polygon and returns the resulting contour.
	/// </summary>
	public IReadOnlyList<Point2<T>> ClipContour(IReadOnlyList<Point2<T>> polygon, Rect2<T> clipRegion)
	{
		MathGuard.ThrowIfNull(polygon);

		ClippingMath.ValidateRectangle(clipRegion);

		if (polygon.Count < 3)
			return [];

		var input = new List<Point2<T>>(polygon.Count);
		var output = new List<Point2<T>>(polygon.Count);

		foreach (var point in polygon)
		{
			MathGuard.ThrowIfNotFinite(point.X, MathGuardExceptionKind.Argument, nameof(polygon), "Polygon coordinates must be finite.");
			MathGuard.ThrowIfNotFinite(point.Y, MathGuardExceptionKind.Argument, nameof(polygon), "Polygon coordinates must be finite.");
			
			AddDistinct(input, point);
		}

		RemoveClosingDuplicate(input);
		ClipAgainstBoundary(input, output, clipRegion.MinX, Boundary.Left);

		(input, output) = (output, input);

		ClipAgainstBoundary(input, output, clipRegion.MaxX, Boundary.Right);

		(input, output) = (output, input);

		ClipAgainstBoundary(input, output, clipRegion.MinY, Boundary.Bottom);

		(input, output) = (output, input);

		ClipAgainstBoundary(input, output, clipRegion.MaxY, Boundary.Top);

		RemoveClosingDuplicate(output);

		return output.Count >= 3
			? output
			: Array.Empty<Point2<T>>();
	}

	private static void ClipAgainstBoundary(List<Point2<T>> input, List<Point2<T>> output, T boundary, Boundary side)
	{
		output.Clear();

		if (input.Count == 0)
			return;

		var previous = input[^1];
		var previousInside = IsInside(previous, boundary, side);

		foreach (var current in input)
		{
			var currentInside = IsInside(current, boundary, side);

			if (previousInside != currentInside)
			{
				var intersection = Intersect(previous, current, boundary, side);

				AddDistinct(output, intersection);
			}

			if (currentInside)
				AddDistinct(output, current);

			previous = current;
			previousInside = currentInside;
		}

		RemoveClosingDuplicate(output);
	}

	private static bool IsInside(Point2<T> point, T boundary, Boundary side)
	{
		return side switch
		{
			Boundary.Left => NumericUtils.GreaterThanOrEqual(point.X, boundary),
			Boundary.Right => NumericUtils.LessThanOrEqual(point.X, boundary),
			Boundary.Bottom => NumericUtils.GreaterThanOrEqual(point.Y, boundary),
			Boundary.Top => NumericUtils.LessThanOrEqual(point.Y, boundary),
			_ => throw new ArgumentOutOfRangeException(nameof(side))
		};
	}

	private static Point2<T> Intersect(Point2<T> start, Point2<T> end, T boundary, Boundary side)
	{
		if (side is Boundary.Left or Boundary.Right)
		{
			var t = ClippingMath.IntersectionParameter(start.X, end.X, boundary);
			return new Point2<T>(boundary, T.Lerp(start.Y, end.Y, t));
		}

		var parameter = ClippingMath.IntersectionParameter(start.Y, end.Y, boundary);
		return new Point2<T>(T.Lerp(start.X, end.X, parameter), boundary);
	}

	private static void AddDistinct(List<Point2<T>> points, Point2<T> point)
	{
		if (points.Count == 0 || !points[^1].Equals(point))
			points.Add(point);
	}

	private static void RemoveClosingDuplicate(List<Point2<T>> points)
	{
		if (points.Count > 1 && points[0].Equals(points[^1]))
			points.RemoveAt(points.Count - 1);
	}

	private enum Boundary : byte
	{
		Left,
		Right,
		Bottom,
		Top
	}
}