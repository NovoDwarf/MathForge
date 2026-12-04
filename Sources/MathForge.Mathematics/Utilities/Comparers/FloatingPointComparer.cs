using JetBrains.Annotations;

namespace MathForge.Utilities.Comparers;

/// <summary>
/// Compares floating-point values using absolute and relative tolerances.
/// Approximate equality is not transitive and must not be used for hashing or sorting.
/// NaN is unordered; equal infinities and signed zeros compare equal.
/// </summary>
public static class FloatingPointComparer
{
    public const double DoubleAbsoluteTolerance = 1e-12;
    public const double DoubleRelativeTolerance = 1e-10;

    public const float SingleAbsoluteTolerance = 1e-6f;
    public const float SingleRelativeTolerance = 1e-5f;

    [Pure]
    public static bool NearlyEquals(double a, double b, double absoluteTolerance = DoubleAbsoluteTolerance, double relativeTolerance = DoubleRelativeTolerance)
    {
        return NumericUtils<double>.ApproximatelySmart(a, b, absoluteTolerance, relativeTolerance);
    }

    [Pure]
    public static bool NearlyEquals(float a, float b, float absoluteTolerance = SingleAbsoluteTolerance, float relativeTolerance = SingleRelativeTolerance)
    {
        return NumericUtils<float>.ApproximatelySmart(a, b, absoluteTolerance, relativeTolerance);
    }

    [Pure]
    public static bool IsNearlyZero(double value, double absoluteTolerance = DoubleAbsoluteTolerance)
    {
        return NearlyEquals(value, 0.0, absoluteTolerance, 0.0);
    }

    [Pure]
    public static bool IsNearlyZero(float value, float absoluteTolerance = SingleAbsoluteTolerance)
    {
        return NearlyEquals(value, 0f, absoluteTolerance, 0f);
    }

    [Pure]
    public static bool LessThan(double a, double b, double absoluteTolerance = DoubleAbsoluteTolerance, double relativeTolerance = DoubleRelativeTolerance)
    {
        return !NearlyEquals(a, b, absoluteTolerance, relativeTolerance) && a < b;
    }

    [Pure]
    public static bool LessThan(float a, float b, float absoluteTolerance = SingleAbsoluteTolerance, float relativeTolerance = SingleRelativeTolerance)
    {
        return !NearlyEquals(a, b, absoluteTolerance, relativeTolerance) && a < b;
    }

    [Pure]
    public static bool GreaterThan(double a, double b, double absoluteTolerance = DoubleAbsoluteTolerance, double relativeTolerance = DoubleRelativeTolerance)
    {
        return !NearlyEquals(a, b, absoluteTolerance, relativeTolerance) && a > b;
    }

    [Pure]
    public static bool GreaterThan(float a, float b, float absoluteTolerance = SingleAbsoluteTolerance, float relativeTolerance = SingleRelativeTolerance)
    {
        return !NearlyEquals(a, b, absoluteTolerance, relativeTolerance) && a > b;
    }

    [Pure]
    public static bool LessThanOrEqual(double a, double b, double absoluteTolerance = DoubleAbsoluteTolerance, double relativeTolerance = DoubleRelativeTolerance)
    {
        return NearlyEquals(a, b, absoluteTolerance, relativeTolerance) || a < b;
    }

    [Pure]
    public static bool LessThanOrEqual(float a, float b, float absoluteTolerance = SingleAbsoluteTolerance, float relativeTolerance = SingleRelativeTolerance)
    {
        return NearlyEquals(a, b, absoluteTolerance, relativeTolerance) || a < b;
    }

    [Pure]
    public static bool GreaterThanOrEqual(double a, double b, double absoluteTolerance = DoubleAbsoluteTolerance, double relativeTolerance = DoubleRelativeTolerance)
    {
        return NearlyEquals(a, b, absoluteTolerance, relativeTolerance) || a > b;
    }

    [Pure]
    public static bool GreaterThanOrEqual(float a, float b, float absoluteTolerance = SingleAbsoluteTolerance, float relativeTolerance = SingleRelativeTolerance)
    {
        return NearlyEquals(a, b, absoluteTolerance, relativeTolerance) || a > b;
    }
}
