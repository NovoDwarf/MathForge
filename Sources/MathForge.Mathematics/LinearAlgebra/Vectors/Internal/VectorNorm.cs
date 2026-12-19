namespace MathForge.LinearAlgebra.Vectors.Internal;

internal static class VectorNorm
{
    public static float Length(float x, float y) 
        => float.Hypot(x, y);

    public static float Length(float x, float y, float z) 
        => float.Hypot(float.Hypot(x, y), z);

    public static float Length(float x, float y, float z, float w)
        => float.Hypot(float.Hypot(x, y), float.Hypot(z, w));

    public static double Length(double x, double y) 
        => double.Hypot(x, y);

    public static double Length(double x, double y, double z) 
        => double.Hypot(double.Hypot(x, y), z);

    public static double Length(double x, double y, double z, double w) 
        => double.Hypot(double.Hypot(x, y), double.Hypot(z, w));
}
