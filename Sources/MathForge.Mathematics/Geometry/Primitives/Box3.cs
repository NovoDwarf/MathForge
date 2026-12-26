using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Geometry.Primitives;

public static class Box3 
{
	public static Box3<T> Empty<T>() where T : INumber<T>
		=> new(Point3.Origin<T>(), Size3.Zero<T>());
	
	public static Box3<T> FromMinMax<T>(Point3<T> min, Point3<T> max) where T : INumber<T>
		=> new(min, new Size3<T>(checked(max.X - min.X), checked(max.Y - min.Y), checked(max.Z - min.Z)));

	public static Box3<T> FromPoints<T>(Point3<T> a, Point3<T> b) where T : INumber<T>
		=> FromMinMax(
			new Point3<T>(T.Min(a.X, b.X), T.Min(a.Y, b.Y), T.Min(a.Z, b.Z)),
			new Point3<T>(T.Max(a.X, b.X), T.Max(a.Y, b.Y), T.Max(a.Z, b.Z)));
}

public readonly record struct Box3<T> where T : INumber<T>
{
	public Box3(Point3<T> position, Size3<T> size)
	{
		MathGuard.ThrowIfNotFinite(position.X);
		MathGuard.ThrowIfNotFinite(position.Y);
		MathGuard.ThrowIfNotFinite(position.Z);

		var maxX = checked(position.X + size.Width);
		var maxY = checked(position.Y + size.Height);
		var maxZ = checked(position.Z + size.Depth);

		MathGuard.ThrowIfNotFinite(maxX);
		MathGuard.ThrowIfNotFinite(maxY);
		MathGuard.ThrowIfNotFinite(maxZ);

		if (NumericUtils.GreaterThan(size.Width, T.Zero))
		    MathGuard.ThrowIfLessThanOrEqual(maxX, position.X, MathGuardExceptionKind.OutOfRangeDefault, nameof(size), null);
		if (NumericUtils.GreaterThan(size.Height, T.Zero))
		    MathGuard.ThrowIfLessThanOrEqual(maxY, position.Y, MathGuardExceptionKind.OutOfRangeDefault, nameof(size), null);
		if (NumericUtils.GreaterThan(size.Depth, T.Zero))
		    MathGuard.ThrowIfLessThanOrEqual(maxZ, position.Z, MathGuardExceptionKind.OutOfRangeDefault, nameof(size), null);

		Position = position;
		Size = size;
	}

	public Box3(T x, T y, T z, T width, T height, T depth) : this(new Point3<T>(x, y, z), new Size3<T>(width, height, depth)) { }

	public Point3<T> Position { get; }

	public Size3<T> Size { get; }

	public T X => Position.X;

	public T Y => Position.Y;

	public T Z => Position.Z;

	public T Width => Size.Width;

	public T Height => Size.Height;

	public T Depth => Size.Depth;

	public T MinX => X;

	public T MinY => Y;

	public T MinZ => Z;

	public T MaxX => checked(X + Width);

	public T MaxY => checked(Y + Height);

	public T MaxZ => checked(Z + Depth);

	public T Volume => Size.Volume;
	
	public Point3<T> Min => Position;

	public Point3<T> Max => new(MaxX, MaxY, MaxZ);
	
	public bool IsEmpty => Size.IsEmpty;
	
	public void Deconstruct(out Point3<T> position, out Size3<T> size)
	{
		position = Position;
		size = Size;
	}
	
	public bool TryIntersect(Box3<T> other, out Box3<T> result)
	{
		var minX = T.Max(MinX, other.MinX);
		var minY = T.Max(MinY, other.MinY);
		var minZ = T.Max(MinZ, other.MinZ);

		var maxX = T.Min(MaxX, other.MaxX);
		var maxY = T.Min(MaxY, other.MaxY);
		var maxZ = T.Min(MaxZ, other.MaxZ);

		if (NumericUtils.GreaterThanOrEqual(minX, maxX) || NumericUtils.GreaterThanOrEqual(minY, maxY) || NumericUtils.GreaterThanOrEqual(minZ, maxZ))
		{
			result = default;
			return false;
		}

		result = Box3.FromMinMax(new Point3<T>(minX, minY, minZ), new Point3<T>(maxX, maxY, maxZ));
		return true;
	}

	public bool Contains(Point3<T> point)
		=> Contains(point.X, point.Y, point.Z);

	public bool Contains(T x, T y, T z)
		=> NumericUtils.GreaterThanOrEqual(x, MinX) && NumericUtils.LessThan(x, MaxX) &&
		   NumericUtils.GreaterThanOrEqual(y, MinY) && NumericUtils.LessThan(y, MaxY) &&
		   NumericUtils.GreaterThanOrEqual(z, MinZ) && NumericUtils.LessThan(z, MaxZ);

	public bool Contains(Box3<T> other)
		=> other.IsEmpty || (!IsEmpty &&
		                     NumericUtils.GreaterThanOrEqual(other.MinX, MinX) && NumericUtils.LessThanOrEqual(other.MaxX, MaxX) &&
		                     NumericUtils.GreaterThanOrEqual(other.MinY, MinY) && NumericUtils.LessThanOrEqual(other.MaxY, MaxY) &&
		                     NumericUtils.GreaterThanOrEqual(other.MinZ, MinZ) && NumericUtils.LessThanOrEqual(other.MaxZ, MaxZ));
	
	public bool Intersects(Box3<T> other)
		=> !IsEmpty && !other.IsEmpty &&
		   NumericUtils.LessThan(MinX, other.MaxX) && NumericUtils.GreaterThan(MaxX, other.MinX) &&
		   NumericUtils.LessThan(MinY, other.MaxY) && NumericUtils.GreaterThan(MaxY, other.MinY) &&
		   NumericUtils.LessThan(MinZ, other.MaxZ) && NumericUtils.GreaterThan(MaxZ, other.MinZ);
	
	public Box3<T> Union(Box3<T> other)
	{
		if (IsEmpty)
			return other;

		if (other.IsEmpty)
			return this;

		return Box3.FromMinMax(
			new Point3<T>(T.Min(MinX, other.MinX), T.Min(MinY, other.MinY), T.Min(MinZ, other.MinZ)),
			new Point3<T>(T.Max(MaxX, other.MaxX), T.Max(MaxY, other.MaxY), T.Max(MaxZ, other.MaxZ)));
	}
	
	public Box3<T> Translate(T dx, T dy, T dz)
		=> new(Position.OffsetChecked(dx, dy, dz), Size);

	public Box3<T> WithPosition(Point3<T> position)
		=> new(position, Size);

	public Box3<T> WithSize(Size3<T> size)
		=> new(Position, size);
	
	public Box3<TResult> ConvertChecked<TResult>() where TResult : INumber<TResult>
		=> new(Position.ConvertChecked<TResult>(), Size.ConvertChecked<TResult>());

	public Box3<TResult> ConvertSaturating<TResult>() where TResult : INumber<TResult>
		=> new(Position.ConvertSaturating<TResult>(), Size.ConvertSaturating<TResult>());

	public Box3<TResult> ConvertTruncating<TResult>() where TResult : INumber<TResult>
		=> new(Position.ConvertTruncating<TResult>(), Size.ConvertTruncating<TResult>());
}