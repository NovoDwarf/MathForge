using System.Collections;
using System.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Intervals;

/// <summary>
/// Creates discrete integer intervals without specifying
/// the type argument explicitly.
/// </summary>
[UsedImplicitly]
public static class DiscreteInterval
{
    /// <summary>Converts the endpoint values and inclusion rules into a discrete interval.</summary>
    /// <typeparam name="T">Numeric type of the components.</typeparam>
    /// <param name="interval">Interval to combine or compare with this one.</param>
    public static DiscreteInterval<T> FromInterval<T>(Interval<T> interval) where T : IBinaryInteger<T> 
        => new(interval.Start, interval.End, interval.StartType, interval.EndType);

    /// <summary>Includes both endpoints in the interval.</summary>
    /// <typeparam name="T">Numeric type of the components.</typeparam>
    /// <param name="start">Lower endpoint before applying its inclusion rule.</param>
    /// <param name="end">Upper endpoint before applying its inclusion rule.</param>
    public static DiscreteInterval<T> Closed<T>(T start, T end) where T : IBinaryInteger<T> 
        => new(start, end, BoundType.Inclusive, BoundType.Inclusive);

    /// <summary>Excludes both endpoints from the interval.</summary>
    /// <typeparam name="T">Numeric type of the components.</typeparam>
    /// <param name="start">Lower endpoint before applying its inclusion rule.</param>
    /// <param name="end">Upper endpoint before applying its inclusion rule.</param>
    public static DiscreteInterval<T> Open<T>(T start, T end) where T : IBinaryInteger<T> 
        => new(start, end, BoundType.Exclusive, BoundType.Exclusive);

    /// <summary>Includes the lower endpoint and excludes the upper endpoint.</summary>
    /// <typeparam name="T">Numeric type of the components.</typeparam>
    /// <param name="start">Lower endpoint before applying its inclusion rule.</param>
    /// <param name="end">Upper endpoint before applying its inclusion rule.</param>
    public static DiscreteInterval<T> ClosedOpen<T>(T start, T end) where T : IBinaryInteger<T>
        => new(start, end, BoundType.Inclusive, BoundType.Exclusive);

    /// <summary>Excludes the lower endpoint and includes the upper endpoint.</summary>
    /// <typeparam name="T">Numeric type of the components.</typeparam>
    /// <param name="start">Lower endpoint before applying its inclusion rule.</param>
    /// <param name="end">Upper endpoint before applying its inclusion rule.</param>
    public static DiscreteInterval<T> OpenClosed<T>(T start, T end) where T : IBinaryInteger<T> 
        => new(start, end, BoundType.Exclusive, BoundType.Inclusive);

    /// <summary>Creates an interval containing exactly the supplied value.</summary>
    /// <typeparam name="T">Numeric type of the components.</typeparam>
    /// <param name="value">Value to test or restrict to the interval.</param>
    public static DiscreteInterval<T> Singleton<T>(T value) where T : IBinaryInteger<T> 
        => Closed(value, value);

    /// <summary>Returns an interval containing no values.</summary>
    /// <typeparam name="T">Numeric type of the components.</typeparam>
    public static DiscreteInterval<T> Empty<T>() where T : IBinaryInteger<T> 
        => new();
    
    /// <summary>Creates an interval using the specified inclusion rule for each endpoint.</summary>
    /// <typeparam name="T">Numeric type of the components.</typeparam>
    /// <param name="start">Lower endpoint before applying its inclusion rule.</param>
    /// <param name="end">Upper endpoint before applying its inclusion rule.</param>
    /// <param name="startType">Inclusion rule at the lower endpoint.</param>
    /// <param name="endType">Inclusion rule at the upper endpoint.</param>
    public static DiscreteInterval<T> New<T>(T start, T end, BoundType startType = BoundType.Exclusive, BoundType endType = BoundType.Exclusive) where T : IBinaryInteger<T> 
        => new(start, end, startType, endType);
}

/// <summary>
/// Represents a finite interval of consecutive integer values.
/// </summary>
/// <remarks>
/// Nonempty intervals are stored in canonical form with
/// inclusive endpoints. The default interval is empty.
/// </remarks>
public readonly struct DiscreteInterval<TInteger> : IEquatable<DiscreteInterval<TInteger>>, IEnumerable<TInteger>
    where TInteger : IBinaryInteger<TInteger>
{
    private readonly TInteger _start;
    private readonly TInteger _end;

    private readonly bool _hasValues;

    /// <summary>Resolves endpoint inclusion to the first and last admissible integers.</summary>
    /// <param name="start">Lower endpoint before applying its inclusion rule.</param>
    /// <param name="end">Upper endpoint before applying its inclusion rule.</param>
    /// <param name="startType">Inclusion rule at the lower endpoint.</param>
    /// <param name="endType">Inclusion rule at the upper endpoint.</param>
    public DiscreteInterval(TInteger start, TInteger end, BoundType startType = BoundType.Exclusive, BoundType endType = BoundType.Exclusive)
    {
        MathGuard.ThrowIfGreaterThan(start, end);

        MathGuard.ThrowIfNotDefined(startType, MathGuardExceptionKind.Argument, nameof(startType), "Boundary type must be defined.");
        MathGuard.ThrowIfNotDefined(endType, MathGuardExceptionKind.Argument, nameof(endType), "Boundary type must be defined.");

        _start = TInteger.Zero;
        _end = TInteger.Zero;
        _hasValues = false;

        if (startType == BoundType.Exclusive)
        {
            if (start == end)
                return;

            start = checked(start + TInteger.One);
        }

        if (endType == BoundType.Exclusive)
        {
            if (start == end)
                return;

            end = checked(end - TInteger.One);
        }

        if (start > end)
            return;

        _start = start;
        _end = end;
        _hasValues = true;
    }

    private DiscreteInterval(TInteger start, TInteger end)
    {
        _start = start;
        _end = end;
        _hasValues = true;
    }
    
    #region Characteristics

    /// <summary>Gets the lower endpoint.</summary>
    public TInteger Start => IsEmpty ? TInteger.Zero : _start;

    /// <summary>Gets the upper endpoint.</summary>
    public TInteger End => IsEmpty ? TInteger.Zero : _end;

    /// <summary>Gets the inclusion rule for the lower endpoint.</summary>
    public BoundType StartType => IsEmpty ? BoundType.Exclusive : BoundType.Inclusive;

    /// <summary>Gets the inclusion rule for the upper endpoint.</summary>
    public BoundType EndType => IsEmpty ? BoundType.Exclusive : BoundType.Inclusive;

    /// <summary>Indicates whether the region contains no points.</summary>
    public bool IsEmpty => !_hasValues;

    /// <summary>Indicates whether the interval contains exactly one value.</summary>
    public bool IsSingleton => _hasValues && _start == _end;

    /// <summary>
    /// Gets the exact number of integers in the interval.
    /// </summary>
    public BigInteger Count
    {
        get
        {
            if (IsEmpty)
                return BigInteger.Zero;

            return BigInteger.CreateChecked(_end) - BigInteger.CreateChecked(_start) + BigInteger.One;
        }
    }

    /// <summary>
    /// Gets the distance between the endpoints.
    /// </summary>
    public BigInteger Width
    {
        get
        {
            if (IsEmpty)
                return BigInteger.Zero;

            return BigInteger.CreateChecked(_end) - BigInteger.CreateChecked(_start);
        }
    }

    #endregion

    #region Membership

    /// <summary>Tests whether the supplied value or interval lies entirely within these endpoints.</summary>
    /// <param name="value">Value to test or restrict to the interval.</param>
    public bool Contains(TInteger value)
    {
        return _hasValues && value >= _start && value <= _end;
    }

    /// <summary>Tests whether the supplied value or interval lies entirely within these endpoints.</summary>
    /// <param name="interval">Interval to combine or compare with this one.</param>
    public bool Contains(DiscreteInterval<TInteger> interval)
    {
        if (interval.IsEmpty)
            return true;

        if (IsEmpty)
            return false;

        return interval._start >= _start && interval._end <= _end;
    }

    /// <summary>Restricts the input to the nearest point within the bounds.</summary>
    /// <param name="value">Value to test or restrict to the interval.</param>
    public TInteger Clamp(TInteger value)
    {
        return !IsEmpty 
            ? TInteger.Clamp(value, _start, _end) 
            : throw new InvalidOperationException("Cannot clamp to an empty interval.");
    }

    #endregion

    #region Set Operations

    /// <summary>Tests whether the intervals share an included value.</summary>
    /// <param name="interval">Interval to combine or compare with this one.</param>
    public bool Intersects(DiscreteInterval<TInteger> interval)
    {
        if (IsEmpty || interval.IsEmpty)
            return false;

        return _start <= interval._end && interval._start <= _end;
    }

    /// <summary>
    /// Determines whether two disjoint intervals are adjacent.
    /// </summary>
    public bool IsAdjacentTo(DiscreteInterval<TInteger> interval)
    {
        if (IsEmpty || interval.IsEmpty)
            return false;

        if (_end < interval._start)
            return checked(_end + TInteger.One) == interval._start;

        if (interval._end < _start)
            return checked(interval._end + TInteger.One) == _start;

        return false;
    }

    /// <summary>Returns the common portion of the two intervals, or an empty interval if they are disjoint.</summary>
    /// <param name="interval">Interval to combine or compare with this one.</param>
    public DiscreteInterval<TInteger> Intersection(DiscreteInterval<TInteger> interval)
    {
        if (!Intersects(interval))
            return DiscreteInterval.Empty<TInteger>();

        var start = TInteger.Max(_start, interval._start);
        var end = TInteger.Min(_end, interval._end);

        return new DiscreteInterval<TInteger>(start, end);
    }

    /// <summary>Returns the intervals covering precisely the values in either operand.</summary>
    /// <param name="interval">Interval to combine or compare with this one.</param>
    public DiscreteInterval<TInteger>[] Union(DiscreteInterval<TInteger> interval)
    {
        if (IsEmpty)
            return interval.IsEmpty ? [] : [interval];

        if (interval.IsEmpty)
            return [this];

        if (!Intersects(interval) && !IsAdjacentTo(interval))
            return _start <= interval._start ? [this, interval] : [interval, this];
       
        var start = TInteger.Min(_start, interval._start);
        var end = TInteger.Max(_end, interval._end);

        return [new DiscreteInterval<TInteger>(start, end)];

    }

    /// <summary>
    /// Returns the elements of this interval that do not
    /// belong to the specified interval.
    /// </summary>
    public DiscreteInterval<TInteger>[] Difference(DiscreteInterval<TInteger> interval)
    {
        if (IsEmpty)
            return [];

        if (interval.IsEmpty || !Intersects(interval))
            return [this];

        if (interval.Contains(this))
            return [];

        var hasLeft = _start < interval._start;
        var hasRight = _end > interval._end;

        return hasLeft switch
        {
            true when hasRight =>
            [
                new DiscreteInterval<TInteger>(_start, checked(interval._start - TInteger.One)),
                new DiscreteInterval<TInteger>(checked(interval._end + TInteger.One), _end)
            ],
            true => [new DiscreteInterval<TInteger>(_start, checked(interval._start - TInteger.One))],
            _ => [new DiscreteInterval<TInteger>(checked(interval._end + TInteger.One), _end)]
        };
    }

    /// <summary>
    /// Returns the smallest discrete interval containing
    /// both intervals.
    /// </summary>
    public DiscreteInterval<TInteger> Hull(DiscreteInterval<TInteger> interval)
    {
        if (IsEmpty)
            return interval;

        if (interval.IsEmpty)
            return this;

        return new DiscreteInterval<TInteger>(TInteger.Min(_start, interval._start), TInteger.Max(_end, interval._end));
    }

    #endregion

    #region Generic Set Operations

    /// <summary>Tests whether the intervals share an included value.</summary>
    /// <typeparam name="T">Numeric type of the components.</typeparam>
    /// <param name="interval">Interval to combine or compare with this one.</param>
    public bool Intersects<T>(DiscreteInterval<T> interval) where T : IBinaryInteger<T> 
        => ConvertTo<T>().Intersects(interval);

    /// <summary>Returns the common portion of the two intervals, or an empty interval if they are disjoint.</summary>
    /// <typeparam name="T">Numeric type of the components.</typeparam>
    /// <param name="interval">Interval to combine or compare with this one.</param>
    public DiscreteInterval<T> Intersection<T>(DiscreteInterval<T> interval) where T : IBinaryInteger<T> 
        => ConvertTo<T>().Intersection(interval);

    /// <summary>Returns the intervals covering precisely the values in either operand.</summary>
    /// <typeparam name="T">Numeric type of the components.</typeparam>
    /// <param name="interval">Interval to combine or compare with this one.</param>
    public DiscreteInterval<T>[] Union<T>(DiscreteInterval<T> interval) where T : IBinaryInteger<T>
        => ConvertTo<T>().Union(interval);

    /// <summary>Returns the absolute difference between the two channels.</summary>
    /// <typeparam name="T">Numeric type of the components.</typeparam>
    /// <param name="interval">Interval to combine or compare with this one.</param>
    public DiscreteInterval<T>[] Difference<T>(DiscreteInterval<T> interval) where T : IBinaryInteger<T>
        => ConvertTo<T>().Difference(interval);

    /// <summary>Returns the smallest interval containing both operands, including any gap.</summary>
    /// <typeparam name="T">Numeric type of the components.</typeparam>
    /// <param name="interval">Interval to combine or compare with this one.</param>
    public DiscreteInterval<T> Hull<T>(DiscreteInterval<T> interval) where T : IBinaryInteger<T>
        => ConvertTo<T>().Hull(interval);

    #endregion

    #region Indexing

    /// <summary>Returns the included integer at the specified zero-based offset.</summary>
    /// <param name="index">Zero-based offset from the first included integer.</param>
    public TInteger this[BigInteger index]
    {
        get
        {
            MathGuard.ThrowIfNegative(index);
            MathGuard.ThrowIfGreaterThanOrEqual(index, Count);

            return TInteger.CreateChecked(BigInteger.CreateChecked(_start) + index);
        }
    }

    /// <summary>
    /// Returns the zero-based index of the specified value,
    /// or minus one if the value is outside the interval.
    /// </summary>
    public BigInteger IndexOf(TInteger value)
    {
        if (!Contains(value))
            return BigInteger.MinusOne;

        return BigInteger.CreateChecked(value) - BigInteger.CreateChecked(_start);
    }

    #endregion

    #region Conversion

    /// <summary>Converts the representation to the requested numeric type.</summary>
    /// <typeparam name="T">Destination numeric type.</typeparam>
    public DiscreteInterval<T> ConvertTo<T>() where T : IBinaryInteger<T>
    {
        if (IsEmpty)
            return DiscreteInterval.Empty<T>();

        var start = T.CreateChecked(_start);
        var end = T.CreateChecked(_end);

        if (TInteger.CreateChecked(start) != _start || TInteger.CreateChecked(end) != _end)
            throw new InvalidOperationException("Interval endpoints cannot be converted without loss.");

        return DiscreteInterval.Closed(start, end);
    }

    /// <summary>Returns an interval with the same endpoint values and inclusion rules.</summary>
    public Interval<TInteger> ToInterval() 
        => IsEmpty ? Interval.Empty<TInteger>() : Interval.Closed(_start, _end);

    #endregion

    #region Enumeration

    /// <summary>Enumerates the included integers in increasing order.</summary>
    public IEnumerator<TInteger> GetEnumerator()
    {
        if (IsEmpty)
            yield break;

        var current = _start;

        while (true)
        {
            yield return current;

            if (current == _end)
                yield break;

            current = checked(current + TInteger.One);
        }
    }

    IEnumerator IEnumerable.GetEnumerator() 
        => GetEnumerator();

    #endregion

    #region Equality

    /// <summary>Tests whether the supplied value is equal to this instance.</summary>
    public bool Equals(DiscreteInterval<TInteger> other)
    {
        if (IsEmpty)
            return other.IsEmpty;

        if (other.IsEmpty)
            return false;

        return _start == other._start && _end == other._end;
    }

    /// <summary>Tests whether the supplied value is equal to this instance.</summary>
    public override bool Equals(object? obj) 
        => obj is DiscreteInterval<TInteger> other && Equals(other);

    /// <summary>Computes a hash code consistent with value equality.</summary>
    public override int GetHashCode() 
        => IsEmpty ? HashCode.Combine(typeof(DiscreteInterval<TInteger>)) : HashCode.Combine(typeof(DiscreteInterval<TInteger>), _start, _end);

    /// <summary>Tests the operands for equality.</summary>
    public static bool operator ==(DiscreteInterval<TInteger> left, DiscreteInterval<TInteger> right) 
        => left.Equals(right);

    /// <summary>Tests the operands for inequality.</summary>
    public static bool operator !=(DiscreteInterval<TInteger> left, DiscreteInterval<TInteger> right)
        => !left.Equals(right);

    /// <summary>Returns a textual representation of the value.</summary>
    public override string ToString()
        => IsEmpty ? "∅" : $"[{_start}, {_end}]";

    #endregion
}