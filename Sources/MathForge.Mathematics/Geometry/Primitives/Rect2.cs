using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Geometry.Primitives;

public static class Rect2
{
    public static Rect2<T> Empty<T>() where T : INumber<T>
        => new(Point2.Origin<T>(), Size2.Zero<T>());
    
    public static Rect2<T> FromMinMax<T>(Point2<T> min, Point2<T> max) where T : INumber<T> 
        => new(min, new Size2<T>(checked(max.X - min.X), checked(max.Y - min.Y)));
    
    public static Rect2<T> FromPoints<T>(Point2<T> a, Point2<T> b) where T : INumber<T>
        => FromMinMax(
            new Point2<T>(T.Min(a.X, b.X), T.Min(a.Y, b.Y)),
            new Point2<T>(T.Max(a.X, b.X), T.Max(a.Y, b.Y)));
}

public readonly record struct Rect2<T> where T : INumber<T>
{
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

    public Rect2(T x, T y, T width, T height) : this(new Point2<T>(x, y), new Size2<T>(width, height)) { }

    public Point2<T> Position { get; }

    public Size2<T> Size { get; }

    public T X => Position.X;

    public T Y => Position.Y;

    public T Width => Size.Width;

    public T Height => Size.Height;

    public T MinX => X;

    public T MinY => Y;

    public T MaxX => checked(X + Width);

    public T MaxY => checked(Y + Height);
    
    public T Area => Size.Area;
    
    public Point2<T> Min => Position;

    public Point2<T> Max => new(MaxX, MaxY);
    
    public bool IsEmpty => Size.IsEmpty;
    
    public void Deconstruct(out Point2<T> position, out Size2<T> size)
    {
        position = Position;
        size = Size;
    }
    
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
    
    public bool Contains(Point2<T> point)
        => Contains(point.X, point.Y);

    public bool Contains(T x, T y)
        => NumericUtils.GreaterThanOrEqual(x, MinX) && NumericUtils.LessThan(x, MaxX) && NumericUtils.GreaterThanOrEqual(y, MinY) && NumericUtils.LessThan(y, MaxY);

    public bool Contains(Rect2<T> other)
        => other.IsEmpty || (!IsEmpty && 
                             NumericUtils.GreaterThanOrEqual(other.MinX, MinX) && NumericUtils.LessThanOrEqual(other.MaxX, MaxX) &&
                             NumericUtils.GreaterThanOrEqual(other.MinY, MinY) && NumericUtils.LessThanOrEqual(other.MaxY, MaxY));
    
    public bool Intersects(Rect2<T> other)
        => !IsEmpty && !other.IsEmpty &&
           NumericUtils.LessThan(MinX, other.MaxX) && NumericUtils.GreaterThan(MaxX, other.MinX) &&
           NumericUtils.LessThan(MinY, other.MaxY) && NumericUtils.GreaterThan(MaxY, other.MinY);
    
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
    
    public Rect2<T> Translate(T dx, T dy)
        => new(Position.OffsetChecked(dx, dy), Size);
    
    public Rect2<T> WithPosition(Point2<T> position)
        => new(position, Size);

    public Rect2<T> WithSize(Size2<T> size)
        => new(Position, size);
    
    public Rect2<TResult> ConvertChecked<TResult>() where TResult : INumber<TResult>
        => new(Position.ConvertChecked<TResult>(), Size.ConvertChecked<TResult>());

    public Rect2<TResult> ConvertSaturating<TResult>() where TResult : INumber<TResult>
        => new(Position.ConvertSaturating<TResult>(), Size.ConvertSaturating<TResult>());

    public Rect2<TResult> ConvertTruncating<TResult>() where TResult : INumber<TResult>
        => new(Position.ConvertTruncating<TResult>(), Size.ConvertTruncating<TResult>());
}
