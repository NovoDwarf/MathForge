using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Intervals;

/// <summary>
/// Creates numeric ranges without specifying the type argument explicitly.
/// </summary>
public static class Interval
{
    /// <summary>Returns the closed unit interval [0, 1].</summary>
    /// <typeparam name="T">Numeric type of the components.</typeparam>
    public static Interval<T> Normalized<T>() where T : INumber<T>
        => new(T.Zero, T.One, BoundType.Inclusive, BoundType.Inclusive);

    /// <summary>Includes both endpoints in the interval.</summary>
    /// <typeparam name="T">Numeric type of the components.</typeparam>
    /// <param name="start">Lower endpoint before applying its inclusion rule.</param>
    /// <param name="end">Upper endpoint before applying its inclusion rule.</param>
    public static Interval<T> Closed<T>(T start, T end) where T : INumber<T> 
        => new(start, end, BoundType.Inclusive, BoundType.Inclusive);

    /// <summary>Excludes both endpoints from the interval.</summary>
    /// <typeparam name="T">Numeric type of the components.</typeparam>
    /// <param name="start">Lower endpoint before applying its inclusion rule.</param>
    /// <param name="end">Upper endpoint before applying its inclusion rule.</param>
    public static Interval<T> Open<T>(T start, T end) where T : INumber<T> 
        => new(start, end, BoundType.Exclusive, BoundType.Exclusive);

    /// <summary>Includes the lower endpoint and excludes the upper endpoint.</summary>
    /// <typeparam name="T">Numeric type of the components.</typeparam>
    /// <param name="start">Lower endpoint before applying its inclusion rule.</param>
    /// <param name="end">Upper endpoint before applying its inclusion rule.</param>
    public static Interval<T> ClosedOpen<T>(T start, T end) where T : INumber<T> 
        => new(start, end, BoundType.Inclusive, BoundType.Exclusive);

    /// <summary>Excludes the lower endpoint and includes the upper endpoint.</summary>
    /// <typeparam name="T">Numeric type of the components.</typeparam>
    /// <param name="start">Lower endpoint before applying its inclusion rule.</param>
    /// <param name="end">Upper endpoint before applying its inclusion rule.</param>
    public static Interval<T> OpenClosed<T>(T start, T end) where T : INumber<T> 
        => new(start, end, BoundType.Exclusive, BoundType.Inclusive);

    /// <summary>Creates an interval containing exactly the supplied value.</summary>
    /// <typeparam name="T">Numeric type of the components.</typeparam>
    /// <param name="value">Value to test or restrict to the interval.</param>
    public static Interval<T> Singleton<T>(T value) where T : INumber<T> 
        => Closed(value, value);

    /// <summary>Returns an interval containing no values.</summary>
    /// <typeparam name="T">Numeric type of the components.</typeparam>
    public static Interval<T> Empty<T>() where T : INumber<T>
        => new(T.Zero, T.Zero, BoundType.Exclusive, BoundType.Exclusive);

    /// <summary>Creates an interval using the specified inclusion rule for each endpoint.</summary>
    /// <typeparam name="T">Numeric type of the components.</typeparam>
    /// <param name="start">Lower endpoint before applying its inclusion rule.</param>
    /// <param name="end">Upper endpoint before applying its inclusion rule.</param>
    /// <param name="startType">Inclusion rule at the lower endpoint.</param>
    /// <param name="endType">Inclusion rule at the upper endpoint.</param>
    public static Interval<T> New<T>(T start, T end, BoundType startType = BoundType.Exclusive, BoundType endType = BoundType.Exclusive) where T : INumber<T> 
        => new(start, end, startType, endType);
}

/// <summary>
/// A numeric interval with independently included or excluded endpoints.
/// </summary>
/// <remarks>
/// Constructor endpoints are excluded by default. An interval with equal endpoints is empty unless both are included.
/// The default value represents the closed singleton [0, 0]. Equality compares the stored endpoints and boundary types.
/// </remarks>
[UsedImplicitly]
public readonly struct Interval<TNumber> where TNumber : INumber<TNumber>
{
    /// <summary>Gets the lower endpoint.</summary>
    public TNumber Start { get; }
    /// <summary>Gets the upper endpoint.</summary>
    public TNumber End { get; }

    /// <summary>Gets the inclusion rule for the lower endpoint.</summary>
    public BoundType StartType { get; }
    /// <summary>Gets the inclusion rule for the upper endpoint.</summary>
    public BoundType EndType { get; }

    /// <summary>Indicates whether the region contains no points.</summary>
    public bool IsEmpty => NumericUtils.AreEqual(Start, End) && (StartType == BoundType.Exclusive || EndType == BoundType.Exclusive);
    
    /// <summary>Creates a range whose start does not exceed its end.</summary>
    /// <exception cref="ArgumentOutOfRangeException">An endpoint is NaN, or the start exceeds the end.</exception>
    /// <exception cref="ArgumentException">A boundary type is not defined.</exception>
    public Interval(TNumber start, TNumber end, BoundType startType = BoundType.Exclusive, BoundType endType = BoundType.Exclusive)
    {
        MathGuard.ThrowIfIsNaN(start);
        MathGuard.ThrowIfIsNaN(end);
        MathGuard.ThrowIfGreaterThan(start, end);

        MathGuard.ThrowIfNotDefined(startType, MathGuardExceptionKind.Argument, nameof(startType), "Boundary type must be defined.");
        MathGuard.ThrowIfNotDefined(endType, MathGuardExceptionKind.Argument, nameof(endType), "Boundary type must be defined.");

        Start = start;
        End = end;
        StartType = startType;
        EndType = endType;
    }

    /// <summary>Determines whether the value belongs to this range. NaN is never contained.</summary>
    public bool Contains(TNumber value)
    {
        if (TNumber.IsNaN(value) || IsEmpty)
            return false;

        var aboveStart = StartType == BoundType.Inclusive ? NumericUtils.GreaterThanOrEqual(value, Start) : NumericUtils.GreaterThan(value, Start);
        var belowEnd = EndType == BoundType.Inclusive ? NumericUtils.LessThanOrEqual(value, End) : NumericUtils.LessThan(value, End);

        return aboveStart && belowEnd;
    }

    /// <summary>
    /// Returns the value or the nearest included endpoint.
    /// Throws when the range is empty or the required endpoint is excluded:
    /// an open interval has no nearest real value at that boundary.
    /// </summary>
    /// <param name="value">The value to clamp.</param>
    /// <returns>The value or the nearest included endpoint.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is NaN.</exception>
    /// <exception cref="InvalidOperationException">The range is empty or the nearest endpoint is excluded.</exception>
    public TNumber Clamp(TNumber value)
    {
        MathGuard.ThrowIfIsNaN(value);

        if (IsEmpty)
            throw new InvalidOperationException("Cannot clamp to an empty range.");

        if (Contains(value))
            return value;

        var beforeStart = NumericUtils.LessThanOrEqual(value, Start);
        var boundType = beforeStart ? StartType : EndType;

        if (boundType == BoundType.Exclusive)
            throw new InvalidOperationException("The nearest endpoint is excluded from the range.");

        return beforeStart ? Start : End;
    }

    /// <summary>Tests whether the intervals share an included value.</summary>
    /// <param name="interval">Interval to combine or compare with this one.</param>
    public bool Intersects(Interval<TNumber> interval) => !Intersection(interval).IsEmpty;

    /// <summary>
    /// Converts this interval's endpoints to T using checked numeric conversions before intersecting.
    /// </summary>
    /// <param name="interval"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public bool Intersects<T>(Interval<T> interval) where T : INumber<T> 
        => ConvertTo<T>().Intersects(interval);

    /// <summary>
    /// Converts this interval's endpoints to T using checked numeric conversions before intersecting.
    /// </summary>
    /// <param name="interval"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public Interval<T> Intersection<T>(Interval<T> interval) where T : INumber<T> 
        => ConvertTo<T>().Intersection(interval);

    /// <summary>
    /// Converts this interval's endpoints to T using checked numeric conversions before merging.
    /// </summary>
    /// <param name="interval"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public Interval<T>[] Union<T>(Interval<T> interval) where T : INumber<T> 
        => ConvertTo<T>().Union(interval);

    /// <summary>Returns the common portion of the two intervals, or an empty interval if they are disjoint.</summary>
    /// <param name="interval">Interval to combine or compare with this one.</param>
    public Interval<TNumber> Intersection(Interval<TNumber> interval)
    {
        if (IsEmpty || interval.IsEmpty)
            return Interval.Empty<TNumber>();

        var start = TNumber.Max(Start, interval.Start);
        var end = TNumber.Min(End, interval.End);

        if (NumericUtils.GreaterThan(start, end))
            return Interval.Empty<TNumber>();

        var startType = Contains(start) && interval.Contains(start) ? BoundType.Inclusive : BoundType.Exclusive;
        var endType = Contains(end) && interval.Contains(end) ? BoundType.Inclusive : BoundType.Exclusive;

        return new Interval<TNumber>(start, end, startType, endType);
    }

    /// <summary>Returns the intervals covering precisely the values in either operand.</summary>
    /// <param name="interval">Interval to combine or compare with this one.</param>
    public Interval<TNumber>[] Union(Interval<TNumber> interval)
    {
        if (IsEmpty)
            return interval.IsEmpty ? [] : [interval];

        if (interval.IsEmpty)
            return [this];

        var left = NumericUtils.LessThanOrEqual(Start, interval.Start) ? this : interval;
        var right = NumericUtils.LessThanOrEqual(Start, interval.Start) ? interval : this;
        var hasGap = NumericUtils.LessThan(left.End, right.Start) || (NumericUtils.AreEqual(left.End, right.Start) &&
            left.EndType == BoundType.Exclusive && right.StartType == BoundType.Exclusive);

        if (hasGap)
            return [left, right];

        var start = left.Start;
        var end = TNumber.Max(left.End, right.End);

        var startType = Contains(start) || interval.Contains(start) ? BoundType.Inclusive : BoundType.Exclusive;
        var endType = Contains(end) || interval.Contains(end) ? BoundType.Inclusive : BoundType.Exclusive;

        return [new Interval<TNumber>(start, end, startType, endType)];
    }

    private Interval<T> ConvertTo<T>() where T : INumber<T>
    {
        if (IsEmpty)
            return Interval.Empty<T>();

        var start = T.CreateChecked(Start);
        var end = T.CreateChecked(End);

        if (!NumericUtils.AreEqual(TNumber.CreateChecked(start), Start) || !NumericUtils.AreEqual(TNumber.CreateChecked(end), End))
            throw new InvalidOperationException("Interval endpoints cannot be converted without loss.");

        return new Interval<T>(start, end, StartType, EndType);
    }
}
