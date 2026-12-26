using System.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerics;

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

    public static bool Approximately<TNumber>(TNumber a, TNumber b, TNumber tolerance) where TNumber : INumber<TNumber> 
        => ApproximatelySmart(a, b, tolerance, TNumber.Zero);

    public static bool ApproximatelyZero<TNumber>(TNumber value, TNumber tolerance) where TNumber : INumber<TNumber> 
        => Approximately(value, TNumber.Zero, tolerance);

    public static bool GreaterThan<TNumber>(TNumber a, TNumber b, TNumber tolerance) where TNumber : INumber<TNumber> 
        => !Approximately(a, b, tolerance) && GreaterThan(a, b);

    public static bool LessThan<TNumber>(TNumber a, TNumber b, TNumber tolerance) where TNumber : INumber<TNumber> 
        => !Approximately(a, b, tolerance) && LessThan(a, b);

    public static bool GreaterThanOrEqual<TNumber>(TNumber a, TNumber b, TNumber tolerance) where TNumber : INumber<TNumber>
        => Approximately(a, b, tolerance) || GreaterThan(a, b);

    public static bool LessThanOrEqual<TNumber>(TNumber a, TNumber b, TNumber tolerance) where TNumber : INumber<TNumber> 
        => Approximately(a, b, tolerance) || LessThan(a, b);

    private static void ValidateTolerance<TNumber>(TNumber tolerance, string parameterName) where TNumber : INumber<TNumber>
    {
        const string message = "Tolerance must be finite and non-negative.";
        
        MathGuard.ThrowIfNotFinite(tolerance, parameterName, message);
        MathGuard.ThrowIfNegative(tolerance, parameterName, message);
    }
}
