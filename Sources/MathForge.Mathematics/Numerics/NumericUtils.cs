using System.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerics;

/// <summary>Provides exact numeric ordering and comparisons with explicit absolute or relative tolerances.</summary>
public static class NumericUtils
{
    // Without a tolerance, preserve strict ordering and the numeric type's NaN semantics.
    /// <summary>Tests exact numeric equality, including equality of signed zeros.</summary>
    public static bool AreEqual<TNumber>(TNumber a, TNumber b) where TNumber : INumberBase<TNumber>
        => a == b;

    /// <summary>Tests strict numeric ordering without a tolerance.</summary>
    public static bool LessThan<TNumber>(TNumber a, TNumber b) where TNumber : INumber<TNumber>
        => a < b;

    /// <summary>Tests strict numeric ordering without a tolerance.</summary>
    public static bool GreaterThan<TNumber>(TNumber a, TNumber b) where TNumber : INumber<TNumber>
        => a > b;

    /// <summary>Tests inclusive numeric ordering without a tolerance.</summary>
    public static bool LessThanOrEqual<TNumber>(TNumber a, TNumber b) where TNumber : INumber<TNumber>
        => a <= b;

    /// <summary>Tests inclusive numeric ordering without a tolerance.</summary>
    public static bool GreaterThanOrEqual<TNumber>(TNumber a, TNumber b) where TNumber : INumber<TNumber>
        => a >= b;

    /// <summary>Compares absolute distance and distance relative to the larger magnitude. Equal infinities match and NaN never matches.</summary>
    /// <typeparam name="TNumber">Numeric type used in the comparison or calculation.</typeparam>
    /// <param name="a">First value to compare.</param>
    /// <param name="b">Second value to compare.</param>
    /// <param name="absoluteTolerance">Maximum absolute difference, finite and nonnegative.</param>
    /// <param name="relativeTolerance">Maximum difference relative to the larger magnitude, finite and nonnegative.</param>
    /// <exception cref="System.ArgumentOutOfRangeException">A tolerance is negative or nonfinite.</exception>
    public static bool ApproximatelySmart<TNumber>(TNumber a, TNumber b, TNumber absoluteTolerance, TNumber relativeTolerance) where TNumber : INumber<TNumber>
    {
        // Exact comparisons must not compute a difference that could overflow.
        if (absoluteTolerance == TNumber.Zero && relativeTolerance == TNumber.Zero)
            return AreEqual(a, b);

        ValidateTolerance(absoluteTolerance, nameof(absoluteTolerance));
        ValidateTolerance(relativeTolerance, nameof(relativeTolerance));

        if (AreEqual(a, b))
            return true;

        if (!TNumber.IsFinite(a) || !TNumber.IsFinite(b))
            return false;

        var difference = TNumber.Zero;
        var hasFiniteDifference = false;

        try
        {
            difference = a >= b ? checked(a - b) : checked(b - a);
            hasFiniteDifference = TNumber.IsFinite(difference);

            if (difference <= absoluteTolerance)
                return true;
        }
        catch (OverflowException)
        {
            // The exact difference exceeds the representable absolute tolerance.
        }

        if (relativeTolerance == TNumber.Zero)
            return false;

        if (relativeTolerance >= TNumber.One)
        {
            var sameSign = (a >= TNumber.Zero && b >= TNumber.Zero) || (a <= TNumber.Zero && b <= TNumber.Zero);

            if (sameSign || relativeTolerance >= TNumber.One + TNumber.One)
                return true;

            if (relativeTolerance == TNumber.One)
                return false;
        }

        var scale = TNumber.Max(TNumber.Abs(a), TNumber.Abs(b));

        return hasFiniteDifference
            ? difference / scale <= relativeTolerance
            : TNumber.Abs(a / scale - b / scale) <= relativeTolerance;
    }

    /// <summary>Tests equality within an absolute tolerance, including the tolerance boundary.</summary>
    /// <typeparam name="TNumber">Numeric type used in the comparison or calculation.</typeparam>
    /// <param name="a">First value to compare.</param>
    /// <param name="b">Second value to compare.</param>
    /// <param name="tolerance">Nonnegative absolute comparison tolerance.</param>
    /// <exception cref="System.ArgumentOutOfRangeException">A tolerance is negative or nonfinite.</exception>
    public static bool Approximately<TNumber>(TNumber a, TNumber b, TNumber tolerance) where TNumber : INumber<TNumber> 
        => ApproximatelySmart(a, b, tolerance, TNumber.Zero);

    /// <summary>Tests whether the absolute magnitude is within the specified distance of zero.</summary>
    /// <typeparam name="TNumber">Numeric type used in the comparison or calculation.</typeparam>
    /// <param name="value">Value to compare with zero.</param>
    /// <param name="tolerance">Nonnegative absolute comparison tolerance.</param>
    /// <exception cref="System.ArgumentOutOfRangeException">A tolerance is negative or nonfinite.</exception>
    public static bool ApproximatelyZero<TNumber>(TNumber value, TNumber tolerance) where TNumber : INumber<TNumber> 
        => Approximately(value, TNumber.Zero, tolerance);

    /// <summary>Tests whether the first value is larger by more than the comparison tolerance.</summary>
    /// <typeparam name="TNumber">Numeric type used in the comparison or calculation.</typeparam>
    /// <param name="a">First value to compare.</param>
    /// <param name="b">Second value to compare.</param>
    /// <param name="tolerance">Nonnegative absolute comparison tolerance.</param>
    /// <exception cref="System.ArgumentOutOfRangeException">A tolerance is negative or nonfinite.</exception>
    public static bool GreaterThan<TNumber>(TNumber a, TNumber b, TNumber tolerance) where TNumber : INumber<TNumber> 
        => !Approximately(a, b, tolerance) && GreaterThan(a, b);

    /// <summary>Tests whether the first value is smaller by more than the comparison tolerance.</summary>
    /// <typeparam name="TNumber">Numeric type used in the comparison or calculation.</typeparam>
    /// <param name="a">First value to compare.</param>
    /// <param name="b">Second value to compare.</param>
    /// <param name="tolerance">Nonnegative absolute comparison tolerance.</param>
    /// <exception cref="System.ArgumentOutOfRangeException">A tolerance is negative or nonfinite.</exception>
    public static bool LessThan<TNumber>(TNumber a, TNumber b, TNumber tolerance) where TNumber : INumber<TNumber> 
        => !Approximately(a, b, tolerance) && LessThan(a, b);

    /// <summary>Tests whether the first value is larger or the values agree within tolerance.</summary>
    /// <typeparam name="TNumber">Numeric type used in the comparison or calculation.</typeparam>
    /// <param name="a">First value to compare.</param>
    /// <param name="b">Second value to compare.</param>
    /// <param name="tolerance">Nonnegative absolute comparison tolerance.</param>
    /// <exception cref="System.ArgumentOutOfRangeException">A tolerance is negative or nonfinite.</exception>
    public static bool GreaterThanOrEqual<TNumber>(TNumber a, TNumber b, TNumber tolerance) where TNumber : INumber<TNumber>
        => Approximately(a, b, tolerance) || GreaterThan(a, b);

    /// <summary>Tests whether the first value is smaller or the values agree within tolerance.</summary>
    /// <typeparam name="TNumber">Numeric type used in the comparison or calculation.</typeparam>
    /// <param name="a">First value to compare.</param>
    /// <param name="b">Second value to compare.</param>
    /// <param name="tolerance">Nonnegative absolute comparison tolerance.</param>
    /// <exception cref="System.ArgumentOutOfRangeException">A tolerance is negative or nonfinite.</exception>
    public static bool LessThanOrEqual<TNumber>(TNumber a, TNumber b, TNumber tolerance) where TNumber : INumber<TNumber> 
        => Approximately(a, b, tolerance) || LessThan(a, b);

    private static void ValidateTolerance<TNumber>(TNumber tolerance, string parameterName) where TNumber : INumber<TNumber>
    {
        const string message = "Tolerance must be finite and non-negative.";
        
        MathGuard.ThrowIfNotFinite(tolerance, parameterName, message);
        MathGuard.ThrowIfNegative(tolerance, parameterName, message);
    }
}
