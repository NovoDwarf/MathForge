namespace MathForge.LinearAlgebra.Vectors.Internal;

internal static class VectorInterpolation
{
    public static float Lerp(float a, float b, float t) => (float)Lerp((double)a, b, t);

    public static double Lerp(double a, double b, double t)
    {
        if (!double.IsFinite(a) || !double.IsFinite(b) || !double.IsFinite(t))
            return a + (b - a) * t;

        if (a == b)
            return a;

        double result;
        if ((a <= 0 && b >= 0) || (a >= 0 && b <= 0))
        {
            // Opposite signs avoid overflow in the difference and the two terms
            // have the same sign during extrapolation.
            result = (1 - t) * a + t * b;
        }
        else
        {
            // Same-sign finite endpoints have a representable difference; FMA
            // avoids overflowing the product before it can cancel with a.
            result = double.FusedMultiplyAdd(t, b - a, a);
        }

        return t > 0 && t < 1 ? double.Clamp(result, double.Min(a, b), double.Max(a, b)) : result;
    }
}
