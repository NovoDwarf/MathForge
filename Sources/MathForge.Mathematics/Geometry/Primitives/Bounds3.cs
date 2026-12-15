using System.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Geometry.Primitives;

public static class Bounds3
{
	public static Bounds3<T> Zero<T>() where T : INumber<T>
 		=> new(Point3.Origin<T>(), Point3.Origin<T>());
	
	public static Bounds3<T> FromPoints<T>(Point3<T> a, Point3<T> b) where T : INumber<T>
		=> new(
			new Point3<T>(T.Min(a.X, b.X), T.Min(a.Y, b.Y), T.Min(a.Z, b.Z)),
			new Point3<T>(T.Max(a.X, b.X), T.Max(a.Y, b.Y), T.Max(a.Z, b.Z)));
}

public readonly record struct Bounds3<T> where T : INumber<T>
{
	public Bounds3(Point3<T> min, Point3<T> max)
	{
		MathArgumentException.ThrowIfNotFinite(min.X);
		MathArgumentException.ThrowIfNotFinite(min.Y);
		MathArgumentException.ThrowIfNotFinite(min.Z);
		MathArgumentException.ThrowIfNotFinite(max.X);
		MathArgumentException.ThrowIfNotFinite(max.Y);
		MathArgumentException.ThrowIfNotFinite(max.Z);
		
		MathArgumentException.ThrowIfGreaterThan(min.X, max.X);
		MathArgumentException.ThrowIfGreaterThan(min.Y, max.Y);
		MathArgumentException.ThrowIfGreaterThan(min.Z, max.Z);

		Min = min;
		Max = max;
	}

	public Point3<T> Min { get; }

	public Point3<T> Max { get; }

	public T MinX => Min.X;

	public T MinY => Min.Y;

	public T MinZ => Min.Z;

	public T MaxX => Max.X;

	public T MaxY => Max.Y;

	public T MaxZ => Max.Z;

	public T Width => checked(MaxX - MinX);

	public T Height => checked(MaxY - MinY);

	public T Depth => checked(MaxZ - MinZ);

	public T Volume => Size.Volume;
	
	public Size3<T> Size => new(Width, Height, Depth);
	
	public bool IsDegenerate => MinX == MaxX || MinY == MaxY || MinZ == MaxZ;
	
	public void Deconstruct(out Point3<T> min, out Point3<T> max)
	{
		min = Min;
		max = Max;
	}
	
	public bool TryIntersect(Bounds3<T> other, out Bounds3<T> result)
	{
		var minX = T.Max(MinX, other.MinX);
		var minY = T.Max(MinY, other.MinY);
		var minZ = T.Max(MinZ, other.MinZ);

		var maxX = T.Min(MaxX, other.MaxX);
		var maxY = T.Min(MaxY, other.MaxY);
		var maxZ = T.Min(MaxZ, other.MaxZ);

		if (minX > maxX || minY > maxY || minZ > maxZ)
		{
			result = default;
			return false;
		}

		result = new Bounds3<T>(new Point3<T>(minX, minY, minZ), new Point3<T>(maxX, maxY, maxZ));
		return true;
	}

	public bool Contains(Point3<T> point)
		=> Contains(point.X, point.Y, point.Z);

	public bool Contains(T x, T y, T z)
		=> x >= MinX && x <= MaxX &&
		   y >= MinY && y <= MaxY &&
		   z >= MinZ && z <= MaxZ;

	public bool Contains(Bounds3<T> other)
		=> other.MinX >= MinX && other.MaxX <= MaxX &&
		   other.MinY >= MinY && other.MaxY <= MaxY &&
		   other.MinZ >= MinZ && other.MaxZ <= MaxZ;

	public bool Intersects(Bounds3<T> other)
		=> MinX <= other.MaxX && MaxX >= other.MinX &&
		   MinY <= other.MaxY && MaxY >= other.MinY &&
		   MinZ <= other.MaxZ && MaxZ >= other.MinZ;
	
	public Bounds3<T> Union(Bounds3<T> other)
		=> new(
			new Point3<T>(T.Min(MinX, other.MinX), T.Min(MinY, other.MinY), T.Min(MinZ, other.MinZ)),
			new Point3<T>(T.Max(MaxX, other.MaxX), T.Max(MaxY, other.MaxY), T.Max(MaxZ, other.MaxZ)));

	public Bounds3<T> Encapsulate(Point3<T> point)
		=> new(
			new Point3<T>(T.Min(MinX, point.X), T.Min(MinY, point.Y), T.Min(MinZ, point.Z)),
			new Point3<T>(T.Max(MaxX, point.X), T.Max(MaxY, point.Y), T.Max(MaxZ, point.Z)));

	public Point3<T> Clamp(Point3<T> point)
		=> new(T.Clamp(point.X, MinX, MaxX), T.Clamp(point.Y, MinY, MaxY), T.Clamp(point.Z, MinZ, MaxZ));

	public Bounds3<TResult> ConvertChecked<TResult>() where TResult : INumber<TResult>
		=> new(Min.ConvertChecked<TResult>(), Max.ConvertChecked<TResult>());

	public Bounds3<TResult> ConvertSaturating<TResult>() where TResult : INumber<TResult>
		=> new(Min.ConvertSaturating<TResult>(), Max.ConvertSaturating<TResult>());

	public Bounds3<TResult> ConvertTruncating<TResult>() where TResult : INumber<TResult>
		=> new(Min.ConvertTruncating<TResult>(), Max.ConvertTruncating<TResult>());
}