using System.Numerics;
using MathForge.Geometry.Primitives;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Geometry.Clipping;

/// <summary>
/// Provides shared numerical operations for geometric clipping.
/// </summary>
internal static class ClippingMath
{
	/// <summary>Determines whether a point has finite coordinates.</summary>
	[Pure]
	public static bool IsFinite<T>(Point2<T> point) where T : INumber<T>
		=> T.IsFinite(point.X) && T.IsFinite(point.Y);

	/// <summary>Validates the bounds of a clipping rectangle.</summary>
	public static void ValidateRectangle<T>(Rect2<T> rect) where T : INumber<T>
	{
		MathGuard.ThrowIfNotFinite(rect.MinX);
		MathGuard.ThrowIfNotFinite(rect.MinY);
		MathGuard.ThrowIfNotFinite(rect.MaxX);
		MathGuard.ThrowIfNotFinite(rect.MaxY);

		MathGuard.ThrowIfGreaterThan(rect.MinX, rect.MaxX, MathGuardExceptionKind.Argument, nameof(rect), "The clipping rectangle has invalid bounds.");
		MathGuard.ThrowIfGreaterThan(rect.MinY, rect.MaxY, MathGuardExceptionKind.Argument, nameof(rect), "The clipping rectangle has invalid bounds.");
	}

	/// <summary>
	/// Calculates the interpolation parameter at which
	/// a coordinate reaches the specified boundary.
	/// </summary>
	[Pure]
	public static T IntersectionParameter<T>(T start, T end, T boundary) where T : IFloatingPointIeee754<T>
	{
		if (NumericUtils.AreEqual(boundary, start))
			return T.Zero;

		if (NumericUtils.AreEqual(boundary, end))
			return T.One;

		var numerator = boundary - start;
		var denominator = end - start;

		if (T.IsFinite(numerator) && T.IsFinite(denominator))
			return numerator / denominator;

		var half = Fractions<T>.Half;

		numerator = boundary * half - start * half;
		denominator = end * half - start * half;

		return numerator / denominator;
	}

	/// <summary>
	/// Interpolates between two points.
	/// </summary>
	[Pure]
	public static Point2<T> Interpolate<T>(Point2<T> start, Point2<T> end, T t)
		where T : IFloatingPointIeee754<T>
	{
		if (T.IsZero(t))
			return start;

		if (NumericUtils.AreEqual(t, T.One))
			return end;

		return new Point2<T>(T.Lerp(start.X, end.X, t), T.Lerp(start.Y, end.Y, t));
	}

	/// <summary>
	/// Clamps a point to the bounds of a rectangle.
	/// </summary>
	[Pure]
	public static Point2<T> Clamp<T>(Point2<T> point, Rect2<T> rect) where T : INumber<T>
		=> new(T.Clamp(point.X, rect.MinX, rect.MaxX), T.Clamp(point.Y, rect.MinY, rect.MaxY));
}