using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Geometry.Primitives;

/// <summary>Provides numeric factories for rectangles in 2 dimensions.</summary>
public static class Rect2
{
    /// <summary>Returns the empty region.</summary>
    /// <typeparam name="T">Numeric type of the components.</typeparam>
    public static Rect2<T> Empty<T>() where T : INumber<T>
        => new(Point2.Origin<T>(), Size2.Zero<T>());
    
    /// <summary>Constructs a region from its minimum and maximum corners.</summary>
    /// <typeparam name="T">Numeric type of the components.</typeparam>
    public static Rect2<T> FromMinMax<T>(Point2<T> min, Point2<T> max) where T : INumber<T> 
        => new(min, new Size2<T>(checked(max.X - min.X), checked(max.Y - min.Y)));
    
    /// <summary>Computes the smallest axis-aligned region enclosing the supplied points.</summary>
    /// <typeparam name="T">Numeric type of the components.</typeparam>
    public static Rect2<T> FromPoints<T>(Point2<T> a, Point2<T> b) where T : INumber<T>
        => FromMinMax(
            new Point2<T>(T.Min(a.X, b.X), T.Min(a.Y, b.Y)),
            new Point2<T>(T.Max(a.X, b.X), T.Max(a.Y, b.Y)));
}

/// <summary>Describes an axis-aligned region including the minimum edges and excluding the maximum edges.</summary>
/// <typeparam name="T">Numeric type of the components.</typeparam>
public readonly record struct Rect2<T> where T : INumber<T>
{
    /// <summary>Creates a rectangle from its position and nonnegative extents.</summary>
    public Rect2(Point2<T> position, Size2<T> size)
    {
        MathGuard.ThrowIfNotFinite(position.X);
        MathGuard.ThrowIfNotFinite(position.Y);
        
        var maxX = checked(position.X + size.Width);
        var maxY = checked(position.Y + size.Height);

        MathGuard.ThrowIfNotFinite(maxX);
        MathGuard.ThrowIfNotFinite(maxY);
        
        if (NumericUtils.GreaterThan(size.Width, T.Zero))
            MathGuard.ThrowIfLessThanOrEqual(maxX, position.X, MathGuardExceptionKind.OutOfRangeDefault, nameof(size), null);

        if (NumericUtils.GreaterThan(size.Height, T.Zero))
            MathGuard.ThrowIfLessThanOrEqual(maxY, position.Y, MathGuardExceptionKind.OutOfRangeDefault, nameof(size), null);

        Position = position;
        Size = size;
    }

    /// <summary>Creates a rectangle from its position and nonnegative extents.</summary>
    public Rect2(T x, T y, T width, T height) : this(new Point2<T>(x, y), new Size2<T>(width, height)) { }

    /// <summary>Gets the position of the minimum corner.</summary>
    public Point2<T> Position { get; }

    /// <summary>Gets the extents along the coordinate axes.</summary>
    public Size2<T> Size { get; }

    /// <summary>Gets the coordinate along the X axis.</summary>
    public T X => Position.X;

    /// <summary>Gets the coordinate along the Y axis.</summary>
    public T Y => Position.Y;

    /// <summary>Gets the horizontal extent.</summary>
    public T Width => Size.Width;

    /// <summary>Gets the vertical extent.</summary>
    public T Height => Size.Height;

    /// <summary>Gets the minimum coordinate on the X axis.</summary>
    public T MinX => X;

    /// <summary>Gets the minimum coordinate on the Y axis.</summary>
    public T MinY => Y;

    /// <summary>Gets the maximum coordinate on the X axis.</summary>
    public T MaxX => checked(X + Width);

    /// <summary>Gets the maximum coordinate on the Y axis.</summary>
    public T MaxY => checked(Y + Height);
    
    /// <summary>Gets the product of width and height.</summary>
    public T Area => Size.Area;
    
    /// <summary>Gets the corner with the smallest coordinates.</summary>
    public Point2<T> Min => Position;

    /// <summary>Gets the corner with the largest coordinates.</summary>
    public Point2<T> Max => new(MaxX, MaxY);
    
    /// <summary>Indicates whether the region contains no points.</summary>
    public bool IsEmpty => Size.IsEmpty;
    
    /// <summary>Copies the components to the output parameters in declaration order.</summary>
    public void Deconstruct(out Point2<T> position, out Size2<T> size)
    {
        position = Position;
        size = Size;
    }
    
    /// <summary>Attempts to compute the overlap and writes it on success.</summary>
    public bool TryIntersect(Rect2<T> other, out Rect2<T> result)
    {
        var minX = T.Max(MinX, other.MinX);
        var minY = T.Max(MinY, other.MinY);

        var maxX = T.Min(MaxX, other.MaxX);
        var maxY = T.Min(MaxY, other.MaxY);

        if (NumericUtils.GreaterThanOrEqual(minX, maxX) || NumericUtils.GreaterThanOrEqual(minY, maxY))
        {
            result = default;
            return false;
        }

        result = Rect2.FromMinMax(new Point2<T>(minX, minY), new Point2<T>(maxX, maxY));
        return true;
    }
    
    /// <summary>Tests containment with inclusive lower and exclusive upper coordinates.</summary>
    public bool Contains(Point2<T> point)
        => Contains(point.X, point.Y);

    /// <summary>Tests containment with inclusive lower and exclusive upper coordinates.</summary>
    public bool Contains(T x, T y)
        => NumericUtils.GreaterThanOrEqual(x, MinX) && NumericUtils.LessThan(x, MaxX) && NumericUtils.GreaterThanOrEqual(y, MinY) && NumericUtils.LessThan(y, MaxY);

    /// <summary>Tests containment with inclusive lower and exclusive upper coordinates.</summary>
    public bool Contains(Rect2<T> other)
        => other.IsEmpty || (!IsEmpty && 
                             NumericUtils.GreaterThanOrEqual(other.MinX, MinX) && NumericUtils.LessThanOrEqual(other.MaxX, MaxX) &&
                             NumericUtils.GreaterThanOrEqual(other.MinY, MinY) && NumericUtils.LessThanOrEqual(other.MaxY, MaxY));
    
    /// <summary>Tests whether the two regions have any common point.</summary>
    public bool Intersects(Rect2<T> other)
        => !IsEmpty && !other.IsEmpty &&
           NumericUtils.LessThan(MinX, other.MaxX) && NumericUtils.GreaterThan(MaxX, other.MinX) &&
           NumericUtils.LessThan(MinY, other.MaxY) && NumericUtils.GreaterThan(MaxY, other.MinY);
    
    /// <summary>Returns the smallest axis-aligned region enclosing both operands.</summary>
    public Rect2<T> Union(Rect2<T> other)
    {
        if (IsEmpty)
            return other;

        if (other.IsEmpty)
            return this;

        return Rect2.FromMinMax(
            new Point2<T>(T.Min(MinX, other.MinX), T.Min(MinY, other.MinY)),
            new Point2<T>(T.Max(MaxX, other.MaxX), T.Max(MaxY, other.MaxY)));
    }
    
    /// <summary>Returns a translated copy without changing its shape.</summary>
    public Rect2<T> Translate(T dx, T dy)
        => new(Position.OffsetChecked(dx, dy), Size);
    
    /// <summary>Moves the minimum corner while retaining the current size.</summary>
    public Rect2<T> WithPosition(Point2<T> position)
        => new(position, Size);

    /// <summary>Replaces the extents while retaining the minimum corner.</summary>
    public Rect2<T> WithSize(Size2<T> size)
        => new(Position, size);
    
    /// <summary>Converts each component using checked numeric conversion.</summary>
    /// <typeparam name="TResult">Type of the resulting elements.</typeparam>
    public Rect2<TResult> ConvertChecked<TResult>() where TResult : INumber<TResult>
        => new(Position.ConvertChecked<TResult>(), Size.ConvertChecked<TResult>());

    /// <summary>Converts each component, saturating at the destination type's limits.</summary>
    /// <typeparam name="TResult">Type of the resulting elements.</typeparam>
    public Rect2<TResult> ConvertSaturating<TResult>() where TResult : INumber<TResult>
        => new(Position.ConvertSaturating<TResult>(), Size.ConvertSaturating<TResult>());

    /// <summary>Converts each component using the destination type's truncating conversion.</summary>
    /// <typeparam name="TResult">Type of the resulting elements.</typeparam>
    public Rect2<TResult> ConvertTruncating<TResult>() where TResult : INumber<TResult>
        => new(Position.ConvertTruncating<TResult>(), Size.ConvertTruncating<TResult>());
}
