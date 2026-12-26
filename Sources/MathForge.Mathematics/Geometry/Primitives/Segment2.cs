using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Geometry.Primitives;

public readonly record struct Segment2<T> where T : INumber<T>
{
    public Segment2(Point2<T> start, Point2<T> end)
    {
        MathGuard.ThrowIfNotFinite(start.X);
        MathGuard.ThrowIfNotFinite(start.Y);
        MathGuard.ThrowIfNotFinite(end.X);
        MathGuard.ThrowIfNotFinite(end.Y);

        Start = start;
        End = end;
    }

    public Segment2(T x1, T y1, T x2, T y2) : this(new Point2<T>(x1, y1), new Point2<T>(x2, y2)) { }

    public Point2<T> Start { get; }

    public Point2<T> End { get; }
    
    public Bounds2<T> Bounds => Bounds2.FromPoints(Start, End);
    
    public bool IsDegenerate => Start == End;
    
    public bool IsHorizontal => NumericUtils.AreEqual(Start.Y, End.Y);

    public bool IsVertical => NumericUtils.AreEqual(Start.X, End.X);

    public bool IsAxisAligned => IsHorizontal || IsVertical;
    
    public void Deconstruct(out Point2<T> start, out Point2<T> end)
    {
        start = Start;
        end = End;
    }
    
    public Segment2<T> Reverse()
        => new(End, Start);

    public Segment2<T> Translate(T dx, T dy)
        => new(Start.OffsetChecked(dx, dy), End.OffsetChecked(dx, dy));

    public Segment2<T> WithStart(Point2<T> start)
        => new(start, End);

    public Segment2<T> WithEnd(Point2<T> end)
        => new(Start, end);
    
    public bool GeometricallyEquals(Segment2<T> other)
        => (Start == other.Start && End == other.End) || (Start == other.End && End == other.Start);
    
    public Segment2<TResult> ConvertChecked<TResult>() where TResult : INumber<TResult>
        => new(Start.ConvertChecked<TResult>(), End.ConvertChecked<TResult>());

    public Segment2<TResult> ConvertSaturating<TResult>() where TResult : INumber<TResult>
        => new(Start.ConvertSaturating<TResult>(), End.ConvertSaturating<TResult>());

    public Segment2<TResult> ConvertTruncating<TResult>() where TResult : INumber<TResult>
        => new(Start.ConvertTruncating<TResult>(), End.ConvertTruncating<TResult>());
}

public readonly record struct Segment3<T> where T : INumber<T>
{
    public Segment3(Point3<T> start, Point3<T> end)
    {
        MathGuard.ThrowIfNotFinite(start.X);
        MathGuard.ThrowIfNotFinite(start.Y);
        MathGuard.ThrowIfNotFinite(start.Z);

        MathGuard.ThrowIfNotFinite(end.X);
        MathGuard.ThrowIfNotFinite(end.Y);
        MathGuard.ThrowIfNotFinite(end.Z);

        Start = start;
        End = end;
    }

    public Segment3(T x1, T y1, T z1, T x2, T y2, T z2) : this(new Point3<T>(x1, y1, z1), new Point3<T>(x2, y2, z2)) { }

    public Point3<T> Start { get; }

    public Point3<T> End { get; }

    public Bounds3<T> Bounds => Bounds3.FromPoints(Start, End);
    
    public bool IsDegenerate => Start == End;
    
    public bool IsParallelToX => NumericUtils.AreEqual(Start.Y, End.Y) && NumericUtils.AreEqual(Start.Z, End.Z);

    public bool IsParallelToY => NumericUtils.AreEqual(Start.X, End.X) && NumericUtils.AreEqual(Start.Z, End.Z);

    public bool IsParallelToZ => NumericUtils.AreEqual(Start.X, End.X) && NumericUtils.AreEqual(Start.Y, End.Y);

    public bool IsAxisAligned => IsParallelToX || IsParallelToY || IsParallelToZ;
    
    public void Deconstruct(out Point3<T> start, out Point3<T> end)
    {
        start = Start;
        end = End;
    }
    
    public Segment3<T> Reverse()
        => new(End, Start);

    public Segment3<T> Translate(T dx, T dy, T dz)
        => new(Start.OffsetChecked(dx, dy, dz), End.OffsetChecked(dx, dy, dz));

    public Segment3<T> WithStart(Point3<T> start)
        => new(start, End);

    public Segment3<T> WithEnd(Point3<T> end)
        => new(Start, end);
    
    public bool GeometricallyEquals(Segment3<T> other)
        => (Start == other.Start && End == other.End) || (Start == other.End && End == other.Start);
    
    public Segment3<TResult> ConvertChecked<TResult>() where TResult : INumber<TResult>
        => new(Start.ConvertChecked<TResult>(), End.ConvertChecked<TResult>());

    public Segment3<TResult> ConvertSaturating<TResult>() where TResult : INumber<TResult>
        => new(Start.ConvertSaturating<TResult>(), End.ConvertSaturating<TResult>());

    public Segment3<TResult> ConvertTruncating<TResult>() where TResult : INumber<TResult>
        => new(Start.ConvertTruncating<TResult>(), End.ConvertTruncating<TResult>());
}