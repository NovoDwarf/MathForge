namespace MathForge.Numerics.Comparers;

/// <summary>
/// Compares floating-point values using absolute and relative tolerances.
/// Approximate equality is not transitive and must not be used for hashing or sorting.
/// NaN is unordered; equal infinities and signed zeros compare equal.
/// </summary>
public static class FloatingPointComparer
{
    /// <summary>Default absolute threshold for double-precision comparisons near zero.</summary>
    public const double DoubleAbsoluteTolerance = 1e-12;
    /// <summary>Default relative threshold for double-precision comparisons at larger magnitudes.</summary>
    public const double DoubleRelativeTolerance = 1e-10;

    /// <summary>Default absolute threshold for single-precision comparisons near zero.</summary>
    public const float SingleAbsoluteTolerance = 1e-6f;
    /// <summary>Default relative threshold for single-precision comparisons at larger magnitudes.</summary>
    public const float SingleRelativeTolerance = 1e-5f;

    /// <summary>Tests whether the absolute difference or the difference relative to the larger magnitude is within tolerance. NaN never compares equal.</summary>
    /// <param name="a">First value to compare.</param>
    /// <param name="b">Second value to compare.</param>
    /// <param name="absoluteTolerance">Maximum absolute difference, finite and nonnegative.</param>
    /// <param name="relativeTolerance">Maximum difference relative to the larger magnitude, finite and nonnegative.</param>
    /// <exception cref="System.ArgumentOutOfRangeException">A tolerance is negative or nonfinite.</exception>
    [Pure]
    public static bool NearlyEquals(double a, double b, double absoluteTolerance = DoubleAbsoluteTolerance, double relativeTolerance = DoubleRelativeTolerance) 
        => NumericUtils.ApproximatelySmart(a, b, absoluteTolerance, relativeTolerance);

    /// <summary>Tests whether the absolute difference or the difference relative to the larger magnitude is within tolerance. NaN never compares equal.</summary>
    /// <param name="a">First value to compare.</param>
    /// <param name="b">Second value to compare.</param>
    /// <param name="absoluteTolerance">Maximum absolute difference, finite and nonnegative.</param>
    /// <param name="relativeTolerance">Maximum difference relative to the larger magnitude, finite and nonnegative.</param>
    /// <exception cref="System.ArgumentOutOfRangeException">A tolerance is negative or nonfinite.</exception>
    [Pure]
    public static bool NearlyEquals(float a, float b, float absoluteTolerance = SingleAbsoluteTolerance, float relativeTolerance = SingleRelativeTolerance) 
        => NumericUtils.ApproximatelySmart(a, b, absoluteTolerance, relativeTolerance);

    /// <summary>Tests whether the absolute magnitude is within the specified distance of zero.</summary>
    /// <param name="value">Value to compare with zero.</param>
    /// <param name="absoluteTolerance">Maximum absolute difference, finite and nonnegative.</param>
    /// <exception cref="System.ArgumentOutOfRangeException">A tolerance is negative or nonfinite.</exception>
    [Pure]
    public static bool IsNearlyZero(double value, double absoluteTolerance = DoubleAbsoluteTolerance) 
        => NearlyEquals(value, 0.0, absoluteTolerance, 0.0);

    /// <summary>Tests whether the absolute magnitude is within the specified distance of zero.</summary>
    /// <param name="value">Value to compare with zero.</param>
    /// <param name="absoluteTolerance">Maximum absolute difference, finite and nonnegative.</param>
    /// <exception cref="System.ArgumentOutOfRangeException">A tolerance is negative or nonfinite.</exception>
    [Pure]
    public static bool IsNearlyZero(float value, float absoluteTolerance = SingleAbsoluteTolerance) 
        => NearlyEquals(value, 0f, absoluteTolerance, 0f);

    /// <summary>Tests whether the first value is smaller by more than the comparison tolerance.</summary>
    /// <param name="a">First value to compare.</param>
    /// <param name="b">Second value to compare.</param>
    /// <param name="absoluteTolerance">Maximum absolute difference, finite and nonnegative.</param>
    /// <param name="relativeTolerance">Maximum difference relative to the larger magnitude, finite and nonnegative.</param>
    /// <exception cref="System.ArgumentOutOfRangeException">A tolerance is negative or nonfinite.</exception>
    [Pure]
    public static bool LessThan(double a, double b, double absoluteTolerance = DoubleAbsoluteTolerance, double relativeTolerance = DoubleRelativeTolerance)
        => !NearlyEquals(a, b, absoluteTolerance, relativeTolerance) && NumericUtils.LessThan(a, b);

    /// <summary>Tests whether the first value is smaller by more than the comparison tolerance.</summary>
    /// <param name="a">First value to compare.</param>
    /// <param name="b">Second value to compare.</param>
    /// <param name="absoluteTolerance">Maximum absolute difference, finite and nonnegative.</param>
    /// <param name="relativeTolerance">Maximum difference relative to the larger magnitude, finite and nonnegative.</param>
    /// <exception cref="System.ArgumentOutOfRangeException">A tolerance is negative or nonfinite.</exception>
    [Pure]
    public static bool LessThan(float a, float b, float absoluteTolerance = SingleAbsoluteTolerance, float relativeTolerance = SingleRelativeTolerance) 
        => !NearlyEquals(a, b, absoluteTolerance, relativeTolerance) && NumericUtils.LessThan(a, b);

    /// <summary>Tests whether the first value is larger by more than the comparison tolerance.</summary>
    /// <param name="a">First value to compare.</param>
    /// <param name="b">Second value to compare.</param>
    /// <param name="absoluteTolerance">Maximum absolute difference, finite and nonnegative.</param>
    /// <param name="relativeTolerance">Maximum difference relative to the larger magnitude, finite and nonnegative.</param>
    /// <exception cref="System.ArgumentOutOfRangeException">A tolerance is negative or nonfinite.</exception>
    [Pure]
    public static bool GreaterThan(double a, double b, double absoluteTolerance = DoubleAbsoluteTolerance, double relativeTolerance = DoubleRelativeTolerance) 
        => !NearlyEquals(a, b, absoluteTolerance, relativeTolerance) && NumericUtils.GreaterThan(a, b);

    /// <summary>Tests whether the first value is larger by more than the comparison tolerance.</summary>
    /// <param name="a">First value to compare.</param>
    /// <param name="b">Second value to compare.</param>
    /// <param name="absoluteTolerance">Maximum absolute difference, finite and nonnegative.</param>
    /// <param name="relativeTolerance">Maximum difference relative to the larger magnitude, finite and nonnegative.</param>
    /// <exception cref="System.ArgumentOutOfRangeException">A tolerance is negative or nonfinite.</exception>
    [Pure]
    public static bool GreaterThan(float a, float b, float absoluteTolerance = SingleAbsoluteTolerance, float relativeTolerance = SingleRelativeTolerance) 
        => !NearlyEquals(a, b, absoluteTolerance, relativeTolerance) && NumericUtils.GreaterThan(a, b);

    /// <summary>Tests whether the first value is smaller or the values agree within tolerance.</summary>
    /// <param name="a">First value to compare.</param>
    /// <param name="b">Second value to compare.</param>
    /// <param name="absoluteTolerance">Maximum absolute difference, finite and nonnegative.</param>
    /// <param name="relativeTolerance">Maximum difference relative to the larger magnitude, finite and nonnegative.</param>
    /// <exception cref="System.ArgumentOutOfRangeException">A tolerance is negative or nonfinite.</exception>
    [Pure]
    public static bool LessThanOrEqual(double a, double b, double absoluteTolerance = DoubleAbsoluteTolerance, double relativeTolerance = DoubleRelativeTolerance) 
        => NearlyEquals(a, b, absoluteTolerance, relativeTolerance) || NumericUtils.LessThan(a, b);

    /// <summary>Tests whether the first value is smaller or the values agree within tolerance.</summary>
    /// <param name="a">First value to compare.</param>
    /// <param name="b">Second value to compare.</param>
    /// <param name="absoluteTolerance">Maximum absolute difference, finite and nonnegative.</param>
    /// <param name="relativeTolerance">Maximum difference relative to the larger magnitude, finite and nonnegative.</param>
    /// <exception cref="System.ArgumentOutOfRangeException">A tolerance is negative or nonfinite.</exception>
    [Pure]
    public static bool LessThanOrEqual(float a, float b, float absoluteTolerance = SingleAbsoluteTolerance, float relativeTolerance = SingleRelativeTolerance) 
        => NearlyEquals(a, b, absoluteTolerance, relativeTolerance) || NumericUtils.LessThan(a, b);

    /// <summary>Tests whether the first value is larger or the values agree within tolerance.</summary>
    /// <param name="a">First value to compare.</param>
    /// <param name="b">Second value to compare.</param>
    /// <param name="absoluteTolerance">Maximum absolute difference, finite and nonnegative.</param>
    /// <param name="relativeTolerance">Maximum difference relative to the larger magnitude, finite and nonnegative.</param>
    /// <exception cref="System.ArgumentOutOfRangeException">A tolerance is negative or nonfinite.</exception>
    [Pure]
    public static bool GreaterThanOrEqual(double a, double b, double absoluteTolerance = DoubleAbsoluteTolerance, double relativeTolerance = DoubleRelativeTolerance) 
        => NearlyEquals(a, b, absoluteTolerance, relativeTolerance) || NumericUtils.GreaterThan(a, b);

    /// <summary>Tests whether the first value is larger or the values agree within tolerance.</summary>
    /// <param name="a">First value to compare.</param>
    /// <param name="b">Second value to compare.</param>
    /// <param name="absoluteTolerance">Maximum absolute difference, finite and nonnegative.</param>
    /// <param name="relativeTolerance">Maximum difference relative to the larger magnitude, finite and nonnegative.</param>
    /// <exception cref="System.ArgumentOutOfRangeException">A tolerance is negative or nonfinite.</exception>
    [Pure]
    public static bool GreaterThanOrEqual(float a, float b, float absoluteTolerance = SingleAbsoluteTolerance, float relativeTolerance = SingleRelativeTolerance)
        => NearlyEquals(a, b, absoluteTolerance, relativeTolerance) || NumericUtils.GreaterThan(a, b);
}
