using System.Numerics;

namespace MathForge.Numerical.Interpolation.Geometric;

public class BarycentricInterpolation
{
    public static T Interpolate<T>(T first, T second, T third, T secondWeight, T thirdWeight)
        where T : IFloatingPoint<T>
    {
        var firstWeight = T.One - secondWeight - thirdWeight;
        return first * firstWeight + second * secondWeight + third * thirdWeight;
    }
}
