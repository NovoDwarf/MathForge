using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Geometry.Primitives;

/// <summary>Provides numeric factories for axis-aligned bounds in 2 dimensions.</summary>
public static class Bounds2
{
	/// <summary>Returns a value with all components set to zero.</summary>
	/// <typeparam name="T">Numeric type of the components.</typeparam>
	public static Bounds2<T> Zero<T>() where T : INumber<T>
		=> new(Point2.Origin<T>(), Point2.Origin<T>());
	
	/// <summary>Computes the smallest axis-aligned region enclosing the supplied points.</summary>
	/// <typeparam name="T">Numeric type of the components.</typeparam>
	public static Bounds2<T> FromPoints<T>(Point2<T> a, Point2<T> b) where T : INumber<T> 
		=> new(
			new Point2<T>(T.Min(a.X, b.X), T.Min(a.Y, b.Y)), 
			new Point2<T>(T.Max(a.X, b.X), T.Max(a.Y, b.Y)));
}

/// <summary>Describes axis-aligned bounds including both corner points.</summary>
/// <typeparam name="T">Numeric type of the components.</typeparam>
public readonly record struct Bounds2<T> where T : INumber<T>
{
	/// <summary>Creates planar bounds from the minimum and maximum corners.</summary>
	public Bounds2(Point2<T> min, Point2<T> max)
	{
		MathGuard.ThrowIfNotFinite(min.X);
		MathGuard.ThrowIfNotFinite(min.Y);
		MathGuard.ThrowIfNotFinite(max.X);
		MathGuard.ThrowIfNotFinite(max.Y);
		
		MathGuard.ThrowIfGreaterThan(min.X, max.X);
		MathGuard.ThrowIfGreaterThan(min.Y, max.Y);
		
		Min = min;
		Max = max;
	}

	/// <summary>Gets the corner with the smallest coordinates.</summary>
	public Point2<T> Min { get; }

	/// <summary>Gets the corner with the largest coordinates.</summary>
	public Point2<T> Max { get; }

	/// <summary>Gets the minimum coordinate on the X axis.</summary>
	public T MinX => Min.X;

	/// <summary>Gets the minimum coordinate on the Y axis.</summary>
	public T MinY => Min.Y;

	/// <summary>Gets the maximum coordinate on the X axis.</summary>
	public T MaxX => Max.X;

	/// <summary>Gets the maximum coordinate on the Y axis.</summary>
	public T MaxY => Max.Y;

	/// <summary>Gets the horizontal extent.</summary>
	public T Width => checked(MaxX - MinX);

	/// <summary>Gets the vertical extent.</summary>
	public T Height => checked(MaxY - MinY);
	
	/// <summary>Gets the product of width and height.</summary>
	public T Area => Size.Area;
	
	/// <summary>Gets the extents along the coordinate axes.</summary>
	public Size2<T> Size => new(Width, Height);
	
	/// <summary>Indicates whether at least one axis has zero extent.</summary>
	public bool IsDegenerate => NumericUtils.AreEqual(MinX, MaxX) || NumericUtils.AreEqual(MinY, MaxY);
	
	/// <summary>Copies the components to the output parameters in declaration order.</summary>
	public void Deconstruct(out Point2<T> min, out Point2<T> max)
	{
		min = Min;
		max = Max;
	}
	
	/// <summary>Attempts to compute the overlap and writes it on success.</summary>
	public bool TryIntersect(Bounds2<T> other, out Bounds2<T> result)
	{
		var minX = T.Max(MinX, other.MinX);
		var minY = T.Max(MinY, other.MinY);

		var maxX = T.Min(MaxX, other.MaxX);
		var maxY = T.Min(MaxY, other.MaxY);

		if (NumericUtils.GreaterThan(minX, maxX) || NumericUtils.GreaterThan(minY, maxY))
		{
			result = default;
			return false;
		}

		result = new Bounds2<T>(new Point2<T>(minX, minY), new Point2<T>(maxX, maxY));
		return true;
	}
	
	/// <summary>Tests containment including points on the boundary.</summary>
	public bool Contains(Point2<T> point) 
		=> Contains(point.X, point.Y);

	/// <summary>Tests containment including points on the boundary.</summary>
	public bool Contains(T x, T y) 
		=> NumericUtils.GreaterThanOrEqual(x, MinX) && NumericUtils.LessThanOrEqual(x, MaxX) && NumericUtils.GreaterThanOrEqual(y, MinY) && NumericUtils.LessThanOrEqual(y, MaxY);
	
	/// <summary>Tests containment including points on the boundary.</summary>
	public bool Contains(Bounds2<T> other) 
		=> NumericUtils.GreaterThanOrEqual(other.MinX, MinX) && NumericUtils.LessThanOrEqual(other.MaxX, MaxX) &&
			NumericUtils.GreaterThanOrEqual(other.MinY, MinY) && NumericUtils.LessThanOrEqual(other.MaxY, MaxY);
	
	/// <summary>Tests whether the two regions have any common point.</summary>
	public bool Intersects(Bounds2<T> other) 
		=> NumericUtils.LessThanOrEqual(MinX, other.MaxX) && NumericUtils.GreaterThanOrEqual(MaxX, other.MinX) &&
			NumericUtils.LessThanOrEqual(MinY, other.MaxY) && NumericUtils.GreaterThanOrEqual(MaxY, other.MinY);
	
	/// <summary>Returns the smallest axis-aligned region enclosing both operands.</summary>
	public Bounds2<T> Union(Bounds2<T> other) 
		=> new(new Point2<T>(T.Min(MinX, other.MinX), T.Min(MinY, other.MinY)), new Point2<T>(T.Max(MaxX, other.MaxX), T.Max(MaxY, other.MaxY)));
	
	/// <summary>Returns the smallest bounds containing the original bounds and the supplied input.</summary>
	public Bounds2<T> Encapsulate(Point2<T> point) 
		=> new(new Point2<T>(T.Min(MinX, point.X), T.Min(MinY, point.Y)), new Point2<T>(T.Max(MaxX, point.X), T.Max(MaxY, point.Y)));
	
	/// <summary>Restricts the input to the nearest point within the bounds.</summary>
	public Point2<T> Clamp(Point2<T> point) 
		=> new(T.Clamp(point.X, MinX, MaxX), T.Clamp(point.Y, MinY, MaxY));
	
	/// <summary>Converts each component using checked numeric conversion.</summary>
	/// <typeparam name="TResult">Type of the resulting elements.</typeparam>
	public Bounds2<TResult> ConvertChecked<TResult>() where TResult : INumber<TResult>
		=> new(Min.ConvertChecked<TResult>(), Max.ConvertChecked<TResult>());

	/// <summary>Converts each component, saturating at the destination type's limits.</summary>
	/// <typeparam name="TResult">Type of the resulting elements.</typeparam>
	public Bounds2<TResult> ConvertSaturating<TResult>() where TResult : INumber<TResult> 
		=> new(Min.ConvertSaturating<TResult>(), Max.ConvertSaturating<TResult>());

	/// <summary>Converts each component using the destination type's truncating conversion.</summary>
	/// <typeparam name="TResult">Type of the resulting elements.</typeparam>
	public Bounds2<TResult> ConvertTruncating<TResult>() where TResult : INumber<TResult> 
		=> new(Min.ConvertTruncating<TResult>(), Max.ConvertTruncating<TResult>());
}