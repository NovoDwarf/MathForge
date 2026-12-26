using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Geometry.Primitives;

/// <summary>Represents an oriented straight segment between two endpoints.</summary>
/// <typeparam name="T">Numeric type of the components.</typeparam>
public readonly record struct Segment2<T> where T : INumber<T>
{
    /// <summary>Joins the supplied planar endpoints in order.</summary>
    public Segment2(Point2<T> start, Point2<T> end)
    {
        MathGuard.ThrowIfNotFinite(start.X);
        MathGuard.ThrowIfNotFinite(start.Y);
        MathGuard.ThrowIfNotFinite(end.X);
        MathGuard.ThrowIfNotFinite(end.Y);

        Start = start;
        End = end;
    }

    /// <summary>Joins the supplied planar endpoints in order.</summary>
    public Segment2(T x1, T y1, T x2, T y2) : this(new Point2<T>(x1, y1), new Point2<T>(x2, y2)) { }

    /// <summary>Gets the first point in traversal order.</summary>
    public Point2<T> Start { get; }

    /// <summary>Gets the last point in traversal order.</summary>
    public Point2<T> End { get; }
    
    /// <summary>Gets the smallest axis-aligned bounds enclosing both endpoints.</summary>
    public Bounds2<T> Bounds => Bounds2.FromPoints(Start, End);
    
    /// <summary>Indicates whether the two endpoints coincide.</summary>
    public bool IsDegenerate => Start == End;
    
    /// <summary>Indicates whether both endpoints have the same Y coordinate.</summary>
    public bool IsHorizontal => NumericUtils.AreEqual(Start.Y, End.Y);

    /// <summary>Indicates whether both endpoints have the same X coordinate.</summary>
    public bool IsVertical => NumericUtils.AreEqual(Start.X, End.X);

    /// <summary>Indicates whether the segment follows a coordinate axis.</summary>
    public bool IsAxisAligned => IsHorizontal || IsVertical;
    
    /// <summary>Copies the components to the output parameters in declaration order.</summary>
    public void Deconstruct(out Point2<T> start, out Point2<T> end)
    {
        start = Start;
        end = End;
    }
    
    /// <summary>Returns the same geometry with the traversal direction reversed.</summary>
    public Segment2<T> Reverse()
        => new(End, Start);

    /// <summary>Returns a translated copy without changing its shape.</summary>
    public Segment2<T> Translate(T dx, T dy)
        => new(Start.OffsetChecked(dx, dy), End.OffsetChecked(dx, dy));

    /// <summary>Returns the segment with its first endpoint replaced.</summary>
    public Segment2<T> WithStart(Point2<T> start)
        => new(start, End);

    /// <summary>Returns the segment with its last endpoint replaced.</summary>
    public Segment2<T> WithEnd(Point2<T> end)
        => new(Start, end);
    
    /// <summary>Compares endpoints without regard to traversal direction.</summary>
    public bool GeometricallyEquals(Segment2<T> other)
        => (Start == other.Start && End == other.End) || (Start == other.End && End == other.Start);
    
    /// <summary>Converts each component using checked numeric conversion.</summary>
    /// <typeparam name="TResult">Type of the resulting elements.</typeparam>
    public Segment2<TResult> ConvertChecked<TResult>() where TResult : INumber<TResult>
        => new(Start.ConvertChecked<TResult>(), End.ConvertChecked<TResult>());

    /// <summary>Converts each component, saturating at the destination type's limits.</summary>
    /// <typeparam name="TResult">Type of the resulting elements.</typeparam>
    public Segment2<TResult> ConvertSaturating<TResult>() where TResult : INumber<TResult>
        => new(Start.ConvertSaturating<TResult>(), End.ConvertSaturating<TResult>());

    /// <summary>Converts each component using the destination type's truncating conversion.</summary>
    /// <typeparam name="TResult">Type of the resulting elements.</typeparam>
    public Segment2<TResult> ConvertTruncating<TResult>() where TResult : INumber<TResult>
        => new(Start.ConvertTruncating<TResult>(), End.ConvertTruncating<TResult>());
}

/// <summary>Represents an oriented straight segment between two endpoints.</summary>
/// <typeparam name="T">Numeric type of the components.</typeparam>
public readonly record struct Segment3<T> where T : INumber<T>
{
    /// <summary>Joins the supplied spatial endpoints in order.</summary>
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

    /// <summary>Joins the supplied spatial endpoints in order.</summary>
    public Segment3(T x1, T y1, T z1, T x2, T y2, T z2) : this(new Point3<T>(x1, y1, z1), new Point3<T>(x2, y2, z2)) { }

    /// <summary>Gets the first point in traversal order.</summary>
    public Point3<T> Start { get; }

    /// <summary>Gets the last point in traversal order.</summary>
    public Point3<T> End { get; }

    /// <summary>Gets the smallest axis-aligned bounds enclosing both endpoints.</summary>
    public Bounds3<T> Bounds => Bounds3.FromPoints(Start, End);
    
    /// <summary>Indicates whether the two endpoints coincide.</summary>
    public bool IsDegenerate => Start == End;
    
    /// <summary>Tests whether the segment is parallel to the X axis.</summary>
    public bool IsParallelToX => NumericUtils.AreEqual(Start.Y, End.Y) && NumericUtils.AreEqual(Start.Z, End.Z);

    /// <summary>Tests whether the segment is parallel to the Y axis.</summary>
    public bool IsParallelToY => NumericUtils.AreEqual(Start.X, End.X) && NumericUtils.AreEqual(Start.Z, End.Z);

    /// <summary>Tests whether the segment is parallel to the Z axis.</summary>
    public bool IsParallelToZ => NumericUtils.AreEqual(Start.X, End.X) && NumericUtils.AreEqual(Start.Y, End.Y);

    /// <summary>Indicates whether the segment follows a coordinate axis.</summary>
    public bool IsAxisAligned => IsParallelToX || IsParallelToY || IsParallelToZ;
    
    /// <summary>Copies the components to the output parameters in declaration order.</summary>
    public void Deconstruct(out Point3<T> start, out Point3<T> end)
    {
        start = Start;
        end = End;
    }
    
    /// <summary>Returns the same geometry with the traversal direction reversed.</summary>
    public Segment3<T> Reverse()
        => new(End, Start);

    /// <summary>Returns a translated copy without changing its shape.</summary>
    public Segment3<T> Translate(T dx, T dy, T dz)
        => new(Start.OffsetChecked(dx, dy, dz), End.OffsetChecked(dx, dy, dz));

    /// <summary>Returns the segment with its first endpoint replaced.</summary>
    public Segment3<T> WithStart(Point3<T> start)
        => new(start, End);

    /// <summary>Returns the segment with its last endpoint replaced.</summary>
    public Segment3<T> WithEnd(Point3<T> end)
        => new(Start, end);
    
    /// <summary>Compares endpoints without regard to traversal direction.</summary>
    public bool GeometricallyEquals(Segment3<T> other)
        => (Start == other.Start && End == other.End) || (Start == other.End && End == other.Start);
    
    /// <summary>Converts each component using checked numeric conversion.</summary>
    /// <typeparam name="TResult">Type of the resulting elements.</typeparam>
    public Segment3<TResult> ConvertChecked<TResult>() where TResult : INumber<TResult>
        => new(Start.ConvertChecked<TResult>(), End.ConvertChecked<TResult>());

    /// <summary>Converts each component, saturating at the destination type's limits.</summary>
    /// <typeparam name="TResult">Type of the resulting elements.</typeparam>
    public Segment3<TResult> ConvertSaturating<TResult>() where TResult : INumber<TResult>
        => new(Start.ConvertSaturating<TResult>(), End.ConvertSaturating<TResult>());

    /// <summary>Converts each component using the destination type's truncating conversion.</summary>
    /// <typeparam name="TResult">Type of the resulting elements.</typeparam>
    public Segment3<TResult> ConvertTruncating<TResult>() where TResult : INumber<TResult>
        => new(Start.ConvertTruncating<TResult>(), End.ConvertTruncating<TResult>());
}