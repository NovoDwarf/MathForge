using MathForge.Numerics;
using MathForge.Numerics.Exceptions;
using System.Numerics;
using MathForge.Geometry.Predicates;
using MathForge.Geometry.Primitives;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Summation;

namespace MathForge.Geometry.Polygons;

/// <summary>
/// Provides mathematical operations on polygon contours.
/// </summary>
public static class PolygonMath
{
	/// <summary>
	/// Calculates twice the signed area of a polygon.
	/// </summary>
	[Pure]
	public static T SignedDoubleArea<T>(IReadOnlyList<Point2<T>> polygon) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNull(polygon);

		if (polygon.Count < 3)
			return T.Zero;

		var origin = polygon[0];
		var sum = new CompensatedSum<T>();

		for (var i = 1; i < polygon.Count - 1; i++)
		{
			var a = polygon[i];
			var b = polygon[i + 1];

			var ax = a.X - origin.X;
			var ay = a.Y - origin.Y;

			var bx = b.X - origin.X;
			var by = b.Y - origin.Y;

			sum.Add(T.FusedMultiplyAdd(ax, by, -(ay * bx)));
		}

		return sum.Value;
	}

	/// <summary>Calculates the signed area of a polygon.</summary>
	[Pure]
	public static T SignedArea<T>(IReadOnlyList<Point2<T>> polygon) where T : IFloatingPointIeee754<T>
		=> SignedDoubleArea(polygon) * Fractions<T>.Half;

	/// <summary>Calculates the unsigned area of a polygon.</summary>
	[Pure]
	public static T Area<T>(IReadOnlyList<Point2<T>> polygon) where T : IFloatingPointIeee754<T>
		=> T.Abs(SignedArea(polygon));

	/// <summary>Determines the winding orientation of a polygon.</summary>
	[Pure]
	public static Orientation GetOrientation<T>(IReadOnlyList<Point2<T>> polygon) where T : IFloatingPointIeee754<T>
	{
		var area = SignedDoubleArea(polygon);

		MathGuard.ThrowIfNotFinite(area, MathGuardExceptionKind.Arithmetic, null, "The polygon area is not finite.");

		if (NumericUtils.GreaterThan(area, T.Zero))
			return Orientation.CounterClockwise;

		if (NumericUtils.LessThan(area, T.Zero))
			return Orientation.Clockwise;

		return Orientation.Collinear;
	}
}