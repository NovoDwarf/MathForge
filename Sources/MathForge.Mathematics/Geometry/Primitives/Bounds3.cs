using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Geometry.Primitives;

/// <summary>Provides numeric factories for axis-aligned bounds in 3 dimensions.</summary>
public static class Bounds3
{
	/// <summary>Returns a value with all components set to zero.</summary>
	/// <typeparam name="T">Numeric type of the components.</typeparam>
	public static Bounds3<T> Zero<T>() where T : INumber<T>
 		=> new(Point3.Origin<T>(), Point3.Origin<T>());
	
	/// <summary>Computes the smallest axis-aligned region enclosing the supplied points.</summary>
	/// <typeparam name="T">Numeric type of the components.</typeparam>
	public static Bounds3<T> FromPoints<T>(Point3<T> a, Point3<T> b) where T : INumber<T>
		=> new(
			new Point3<T>(T.Min(a.X, b.X), T.Min(a.Y, b.Y), T.Min(a.Z, b.Z)),
			new Point3<T>(T.Max(a.X, b.X), T.Max(a.Y, b.Y), T.Max(a.Z, b.Z)));
}

/// <summary>Describes axis-aligned bounds including both corner points.</summary>
/// <typeparam name="T">Numeric type of the components.</typeparam>
public readonly record struct Bounds3<T> where T : INumber<T>
{
	/// <summary>Creates spatial bounds from the minimum and maximum corners.</summary>
	public Bounds3(Point3<T> min, Point3<T> max)
	{
		MathGuard.ThrowIfNotFinite(min.X);
		MathGuard.ThrowIfNotFinite(min.Y);
		MathGuard.ThrowIfNotFinite(min.Z);
		MathGuard.ThrowIfNotFinite(max.X);
		MathGuard.ThrowIfNotFinite(max.Y);
		MathGuard.ThrowIfNotFinite(max.Z);
		
		MathGuard.ThrowIfGreaterThan(min.X, max.X);
		MathGuard.ThrowIfGreaterThan(min.Y, max.Y);
		MathGuard.ThrowIfGreaterThan(min.Z, max.Z);

		Min = min;
		Max = max;
	}

	/// <summary>Gets the corner with the smallest coordinates.</summary>
	public Point3<T> Min { get; }

	/// <summary>Gets the corner with the largest coordinates.</summary>
	public Point3<T> Max { get; }

	/// <summary>Gets the minimum coordinate on the X axis.</summary>
	public T MinX => Min.X;

	/// <summary>Gets the minimum coordinate on the Y axis.</summary>
	public T MinY => Min.Y;

	/// <summary>Gets the minimum coordinate on the Z axis.</summary>
	public T MinZ => Min.Z;

	/// <summary>Gets the maximum coordinate on the X axis.</summary>
	public T MaxX => Max.X;

	/// <summary>Gets the maximum coordinate on the Y axis.</summary>
	public T MaxY => Max.Y;

	/// <summary>Gets the maximum coordinate on the Z axis.</summary>
	public T MaxZ => Max.Z;

	/// <summary>Gets the horizontal extent.</summary>
	public T Width => checked(MaxX - MinX);

	/// <summary>Gets the vertical extent.</summary>
	public T Height => checked(MaxY - MinY);

	/// <summary>Gets the extent along the third axis.</summary>
	public T Depth => checked(MaxZ - MinZ);

	/// <summary>Gets the product of width, height and depth.</summary>
	public T Volume => Size.Volume;
	
	/// <summary>Gets the extents along the coordinate axes.</summary>
	public Size3<T> Size => new(Width, Height, Depth);
	
	/// <summary>Indicates whether at least one axis has zero extent.</summary>
	public bool IsDegenerate => NumericUtils.AreEqual(MinX, MaxX) || NumericUtils.AreEqual(MinY, MaxY) || NumericUtils.AreEqual(MinZ, MaxZ);
	
	/// <summary>Copies the components to the output parameters in declaration order.</summary>
	public void Deconstruct(out Point3<T> min, out Point3<T> max)
	{
		min = Min;
		max = Max;
	}
	
	/// <summary>Attempts to compute the overlap and writes it on success.</summary>
	public bool TryIntersect(Bounds3<T> other, out Bounds3<T> result)
	{
		var minX = T.Max(MinX, other.MinX);
		var minY = T.Max(MinY, other.MinY);
		var minZ = T.Max(MinZ, other.MinZ);

		var maxX = T.Min(MaxX, other.MaxX);
		var maxY = T.Min(MaxY, other.MaxY);
		var maxZ = T.Min(MaxZ, other.MaxZ);

		if (NumericUtils.GreaterThan(minX, maxX) || NumericUtils.GreaterThan(minY, maxY) || NumericUtils.GreaterThan(minZ, maxZ))
		{
			result = default;
			return false;
		}

		result = new Bounds3<T>(new Point3<T>(minX, minY, minZ), new Point3<T>(maxX, maxY, maxZ));
		return true;
	}

	/// <summary>Tests containment including points on the boundary.</summary>
	public bool Contains(Point3<T> point)
		=> Contains(point.X, point.Y, point.Z);

	/// <summary>Tests containment including points on the boundary.</summary>
	public bool Contains(T x, T y, T z)
		=> NumericUtils.GreaterThanOrEqual(x, MinX) && NumericUtils.LessThanOrEqual(x, MaxX) &&
		   NumericUtils.GreaterThanOrEqual(y, MinY) && NumericUtils.LessThanOrEqual(y, MaxY) &&
		   NumericUtils.GreaterThanOrEqual(z, MinZ) && NumericUtils.LessThanOrEqual(z, MaxZ);

	/// <summary>Tests containment including points on the boundary.</summary>
	public bool Contains(Bounds3<T> other)
		=> NumericUtils.GreaterThanOrEqual(other.MinX, MinX) && NumericUtils.LessThanOrEqual(other.MaxX, MaxX) &&
		   NumericUtils.GreaterThanOrEqual(other.MinY, MinY) && NumericUtils.LessThanOrEqual(other.MaxY, MaxY) &&
		   NumericUtils.GreaterThanOrEqual(other.MinZ, MinZ) && NumericUtils.LessThanOrEqual(other.MaxZ, MaxZ);

	/// <summary>Tests whether the two regions have any common point.</summary>
	public bool Intersects(Bounds3<T> other)
		=> NumericUtils.LessThanOrEqual(MinX, other.MaxX) && NumericUtils.GreaterThanOrEqual(MaxX, other.MinX) &&
		   NumericUtils.LessThanOrEqual(MinY, other.MaxY) && NumericUtils.GreaterThanOrEqual(MaxY, other.MinY) &&
		   NumericUtils.LessThanOrEqual(MinZ, other.MaxZ) && NumericUtils.GreaterThanOrEqual(MaxZ, other.MinZ);
	
	/// <summary>Returns the smallest axis-aligned region enclosing both operands.</summary>
	public Bounds3<T> Union(Bounds3<T> other)
		=> new(
			new Point3<T>(T.Min(MinX, other.MinX), T.Min(MinY, other.MinY), T.Min(MinZ, other.MinZ)),
			new Point3<T>(T.Max(MaxX, other.MaxX), T.Max(MaxY, other.MaxY), T.Max(MaxZ, other.MaxZ)));

	/// <summary>Returns the smallest bounds containing the original bounds and the supplied input.</summary>
	public Bounds3<T> Encapsulate(Point3<T> point)
		=> new(
			new Point3<T>(T.Min(MinX, point.X), T.Min(MinY, point.Y), T.Min(MinZ, point.Z)),
			new Point3<T>(T.Max(MaxX, point.X), T.Max(MaxY, point.Y), T.Max(MaxZ, point.Z)));

	/// <summary>Restricts the input to the nearest point within the bounds.</summary>
	public Point3<T> Clamp(Point3<T> point)
		=> new(T.Clamp(point.X, MinX, MaxX), T.Clamp(point.Y, MinY, MaxY), T.Clamp(point.Z, MinZ, MaxZ));

	/// <summary>Converts each component using checked numeric conversion.</summary>
	/// <typeparam name="TResult">Type of the resulting elements.</typeparam>
	public Bounds3<TResult> ConvertChecked<TResult>() where TResult : INumber<TResult>
		=> new(Min.ConvertChecked<TResult>(), Max.ConvertChecked<TResult>());

	/// <summary>Converts each component, saturating at the destination type's limits.</summary>
	/// <typeparam name="TResult">Type of the resulting elements.</typeparam>
	public Bounds3<TResult> ConvertSaturating<TResult>() where TResult : INumber<TResult>
		=> new(Min.ConvertSaturating<TResult>(), Max.ConvertSaturating<TResult>());

	/// <summary>Converts each component using the destination type's truncating conversion.</summary>
	/// <typeparam name="TResult">Type of the resulting elements.</typeparam>
	public Bounds3<TResult> ConvertTruncating<TResult>() where TResult : INumber<TResult>
		=> new(Min.ConvertTruncating<TResult>(), Max.ConvertTruncating<TResult>());
}