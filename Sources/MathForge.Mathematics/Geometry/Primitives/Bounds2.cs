using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Geometry.Primitives;

public static class Bounds2
{
	public static Bounds2<T> Zero<T>() where T : INumber<T>
		=> new(Point2.Origin<T>(), Point2.Origin<T>());
	
	public static Bounds2<T> FromPoints<T>(Point2<T> a, Point2<T> b) where T : INumber<T> 
		=> new(
			new Point2<T>(T.Min(a.X, b.X), T.Min(a.Y, b.Y)), 
			new Point2<T>(T.Max(a.X, b.X), T.Max(a.Y, b.Y)));
}

public readonly record struct Bounds2<T> where T : INumber<T>
{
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

	public Point2<T> Min { get; }

	public Point2<T> Max { get; }

	public T MinX => Min.X;

	public T MinY => Min.Y;

	public T MaxX => Max.X;

	public T MaxY => Max.Y;

	public T Width => checked(MaxX - MinX);

	public T Height => checked(MaxY - MinY);
	
	public T Area => Size.Area;
	
	public Size2<T> Size => new(Width, Height);
	
	public bool IsDegenerate => NumericUtils.AreEqual(MinX, MaxX) || NumericUtils.AreEqual(MinY, MaxY);
	
	public void Deconstruct(out Point2<T> min, out Point2<T> max)
	{
		min = Min;
		max = Max;
	}
	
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
	
	public bool Contains(Point2<T> point) 
		=> Contains(point.X, point.Y);

	public bool Contains(T x, T y) 
		=> NumericUtils.GreaterThanOrEqual(x, MinX) && NumericUtils.LessThanOrEqual(x, MaxX) && NumericUtils.GreaterThanOrEqual(y, MinY) && NumericUtils.LessThanOrEqual(y, MaxY);
	
	public bool Contains(Bounds2<T> other) 
		=> NumericUtils.GreaterThanOrEqual(other.MinX, MinX) && NumericUtils.LessThanOrEqual(other.MaxX, MaxX) &&
			NumericUtils.GreaterThanOrEqual(other.MinY, MinY) && NumericUtils.LessThanOrEqual(other.MaxY, MaxY);
	
	public bool Intersects(Bounds2<T> other) 
		=> NumericUtils.LessThanOrEqual(MinX, other.MaxX) && NumericUtils.GreaterThanOrEqual(MaxX, other.MinX) &&
			NumericUtils.LessThanOrEqual(MinY, other.MaxY) && NumericUtils.GreaterThanOrEqual(MaxY, other.MinY);
	
	public Bounds2<T> Union(Bounds2<T> other) 
		=> new(new Point2<T>(T.Min(MinX, other.MinX), T.Min(MinY, other.MinY)), new Point2<T>(T.Max(MaxX, other.MaxX), T.Max(MaxY, other.MaxY)));
	
	public Bounds2<T> Encapsulate(Point2<T> point) 
		=> new(new Point2<T>(T.Min(MinX, point.X), T.Min(MinY, point.Y)), new Point2<T>(T.Max(MaxX, point.X), T.Max(MaxY, point.Y)));
	
	public Point2<T> Clamp(Point2<T> point) 
		=> new(T.Clamp(point.X, MinX, MaxX), T.Clamp(point.Y, MinY, MaxY));
	
	public Bounds2<TResult> ConvertChecked<TResult>() where TResult : INumber<TResult>
		=> new(Min.ConvertChecked<TResult>(), Max.ConvertChecked<TResult>());

	public Bounds2<TResult> ConvertSaturating<TResult>() where TResult : INumber<TResult> 
		=> new(Min.ConvertSaturating<TResult>(), Max.ConvertSaturating<TResult>());

	public Bounds2<TResult> ConvertTruncating<TResult>() where TResult : INumber<TResult> 
		=> new(Min.ConvertTruncating<TResult>(), Max.ConvertTruncating<TResult>());
}