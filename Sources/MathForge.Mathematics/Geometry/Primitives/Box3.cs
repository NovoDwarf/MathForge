using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Geometry.Primitives;

/// <summary>Provides numeric factories for boxes in 3 dimensions.</summary>
public static class Box3 
{
	/// <summary>Returns the empty region.</summary>
	/// <typeparam name="T">Numeric type of the components.</typeparam>
	public static Box3<T> Empty<T>() where T : INumber<T>
		=> new(Point3.Origin<T>(), Size3.Zero<T>());
	
	/// <summary>Constructs a region from its minimum and maximum corners.</summary>
	/// <typeparam name="T">Numeric type of the components.</typeparam>
	public static Box3<T> FromMinMax<T>(Point3<T> min, Point3<T> max) where T : INumber<T>
		=> new(min, new Size3<T>(checked(max.X - min.X), checked(max.Y - min.Y), checked(max.Z - min.Z)));

	/// <summary>Computes the smallest axis-aligned region enclosing the supplied points.</summary>
	/// <typeparam name="T">Numeric type of the components.</typeparam>
	public static Box3<T> FromPoints<T>(Point3<T> a, Point3<T> b) where T : INumber<T>
		=> FromMinMax(
			new Point3<T>(T.Min(a.X, b.X), T.Min(a.Y, b.Y), T.Min(a.Z, b.Z)),
			new Point3<T>(T.Max(a.X, b.X), T.Max(a.Y, b.Y), T.Max(a.Z, b.Z)));
}

/// <summary>Describes an axis-aligned region including the minimum edges and excluding the maximum edges.</summary>
/// <typeparam name="T">Numeric type of the components.</typeparam>
public readonly record struct Box3<T> where T : INumber<T>
{
	/// <summary>Creates a box from its position and nonnegative extents.</summary>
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

	/// <summary>Creates a box from its position and nonnegative extents.</summary>
	public Box3(T x, T y, T z, T width, T height, T depth) : this(new Point3<T>(x, y, z), new Size3<T>(width, height, depth)) { }

	/// <summary>Gets the position of the minimum corner.</summary>
	public Point3<T> Position { get; }

	/// <summary>Gets the extents along the coordinate axes.</summary>
	public Size3<T> Size { get; }

	/// <summary>Gets the coordinate along the X axis.</summary>
	public T X => Position.X;

	/// <summary>Gets the coordinate along the Y axis.</summary>
	public T Y => Position.Y;

	/// <summary>Gets the coordinate along the Z axis.</summary>
	public T Z => Position.Z;

	/// <summary>Gets the horizontal extent.</summary>
	public T Width => Size.Width;

	/// <summary>Gets the vertical extent.</summary>
	public T Height => Size.Height;

	/// <summary>Gets the extent along the third axis.</summary>
	public T Depth => Size.Depth;

	/// <summary>Gets the minimum coordinate on the X axis.</summary>
	public T MinX => X;

	/// <summary>Gets the minimum coordinate on the Y axis.</summary>
	public T MinY => Y;

	/// <summary>Gets the minimum coordinate on the Z axis.</summary>
	public T MinZ => Z;

	/// <summary>Gets the maximum coordinate on the X axis.</summary>
	public T MaxX => checked(X + Width);

	/// <summary>Gets the maximum coordinate on the Y axis.</summary>
	public T MaxY => checked(Y + Height);

	/// <summary>Gets the maximum coordinate on the Z axis.</summary>
	public T MaxZ => checked(Z + Depth);

	/// <summary>Gets the product of width, height and depth.</summary>
	public T Volume => Size.Volume;
	
	/// <summary>Gets the corner with the smallest coordinates.</summary>
	public Point3<T> Min => Position;

	/// <summary>Gets the corner with the largest coordinates.</summary>
	public Point3<T> Max => new(MaxX, MaxY, MaxZ);
	
	/// <summary>Indicates whether the region contains no points.</summary>
	public bool IsEmpty => Size.IsEmpty;
	
	/// <summary>Copies the components to the output parameters in declaration order.</summary>
	public void Deconstruct(out Point3<T> position, out Size3<T> size)
	{
		position = Position;
		size = Size;
	}
	
	/// <summary>Attempts to compute the overlap and writes it on success.</summary>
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

	/// <summary>Tests containment with inclusive lower and exclusive upper coordinates.</summary>
	public bool Contains(Point3<T> point)
		=> Contains(point.X, point.Y, point.Z);

	/// <summary>Tests containment with inclusive lower and exclusive upper coordinates.</summary>
	public bool Contains(T x, T y, T z)
		=> NumericUtils.GreaterThanOrEqual(x, MinX) && NumericUtils.LessThan(x, MaxX) &&
		   NumericUtils.GreaterThanOrEqual(y, MinY) && NumericUtils.LessThan(y, MaxY) &&
		   NumericUtils.GreaterThanOrEqual(z, MinZ) && NumericUtils.LessThan(z, MaxZ);

	/// <summary>Tests containment with inclusive lower and exclusive upper coordinates.</summary>
	public bool Contains(Box3<T> other)
		=> other.IsEmpty || (!IsEmpty &&
		                     NumericUtils.GreaterThanOrEqual(other.MinX, MinX) && NumericUtils.LessThanOrEqual(other.MaxX, MaxX) &&
		                     NumericUtils.GreaterThanOrEqual(other.MinY, MinY) && NumericUtils.LessThanOrEqual(other.MaxY, MaxY) &&
		                     NumericUtils.GreaterThanOrEqual(other.MinZ, MinZ) && NumericUtils.LessThanOrEqual(other.MaxZ, MaxZ));
	
	/// <summary>Tests whether the two regions have any common point.</summary>
	public bool Intersects(Box3<T> other)
		=> !IsEmpty && !other.IsEmpty &&
		   NumericUtils.LessThan(MinX, other.MaxX) && NumericUtils.GreaterThan(MaxX, other.MinX) &&
		   NumericUtils.LessThan(MinY, other.MaxY) && NumericUtils.GreaterThan(MaxY, other.MinY) &&
		   NumericUtils.LessThan(MinZ, other.MaxZ) && NumericUtils.GreaterThan(MaxZ, other.MinZ);
	
	/// <summary>Returns the smallest axis-aligned region enclosing both operands.</summary>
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
	
	/// <summary>Returns a translated copy without changing its shape.</summary>
	public Box3<T> Translate(T dx, T dy, T dz)
		=> new(Position.OffsetChecked(dx, dy, dz), Size);

	/// <summary>Moves the minimum corner while retaining the current size.</summary>
	public Box3<T> WithPosition(Point3<T> position)
		=> new(position, Size);

	/// <summary>Replaces the extents while retaining the minimum corner.</summary>
	public Box3<T> WithSize(Size3<T> size)
		=> new(Position, size);
	
	/// <summary>Converts each component using checked numeric conversion.</summary>
	/// <typeparam name="TResult">Type of the resulting elements.</typeparam>
	public Box3<TResult> ConvertChecked<TResult>() where TResult : INumber<TResult>
		=> new(Position.ConvertChecked<TResult>(), Size.ConvertChecked<TResult>());

	/// <summary>Converts each component, saturating at the destination type's limits.</summary>
	/// <typeparam name="TResult">Type of the resulting elements.</typeparam>
	public Box3<TResult> ConvertSaturating<TResult>() where TResult : INumber<TResult>
		=> new(Position.ConvertSaturating<TResult>(), Size.ConvertSaturating<TResult>());

	/// <summary>Converts each component using the destination type's truncating conversion.</summary>
	/// <typeparam name="TResult">Type of the resulting elements.</typeparam>
	public Box3<TResult> ConvertTruncating<TResult>() where TResult : INumber<TResult>
		=> new(Position.ConvertTruncating<TResult>(), Size.ConvertTruncating<TResult>());
}