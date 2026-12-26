using System.Numerics;

namespace MathForge.Numerical.Interpolation.Geometric;

/// <summary>Combines vertex values using barycentric weights.</summary>
[UsedImplicitly]
public static class BarycentricInterpolation
{
    /// <summary>Combines vertex values using barycentric weights.</summary>
    /// <typeparam name="T">Numeric representation used for the calculation.</typeparam>
    [Pure]
    public static T Interpolate<T>(T first, T second, T third, T secondWeight, T thirdWeight) where T : IFloatingPoint<T>
    {
        var firstWeight = T.One - secondWeight - thirdWeight;
        return first * firstWeight + second * secondWeight + third * thirdWeight;
    }
}
