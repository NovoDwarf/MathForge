using MathForge.Numerics;

namespace MathForge.LinearAlgebra.Vectors.Internal;

internal static class VectorNormalization
{
    public static bool TryNormalize(double x, double y, double z, double w, out (double X, double Y, double Z, double W) result)
    {
        result = default;
      
        if (!double.IsFinite(x) || !double.IsFinite(y) || !double.IsFinite(z) || !double.IsFinite(w))
            return false;

        var scale = double.Max(double.Max(double.Abs(x), double.Abs(y)), double.Max(double.Abs(z), double.Abs(w)));
       
        if (NumericUtils.AreEqual(scale, 0))
            return false;

        var sx = x / scale;
        var sy = y / scale;
        var sz = z / scale;
        var sw = w / scale;
        var length = VectorNorm.Length(sx, sy, sz, sw);
        
        result = (sx / length, sy / length, sz / length, sw / length);
        
        return true;
    }
}
