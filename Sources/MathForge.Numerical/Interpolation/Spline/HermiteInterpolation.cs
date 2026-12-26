using System.Numerics;
using MathForge.Numerics.Constants;

namespace MathForge.Numerical.Interpolation.Spline;

/// <summary>Interpolates endpoint values using the supplied tangent information.</summary>
[UsedImplicitly]
public static class HermiteInterpolation
{
	/// <summary>Interpolates endpoint values using the supplied tangent information.</summary>
	/// <typeparam name="T">Numeric representation used for the calculation.</typeparam>
	[Pure]
    public static T Interpolate<T>(T start, T end, T startTangent, T endTangent, T t) where T : IFloatingPoint<T>
    {
        var two = Numbers<T>.Two;
        var three = Numbers<T>.Three;
       
        var squared = t * t;
        var cubed = squared * t;

        return (two * cubed - three * squared + T.One) * start
               + (cubed - two * squared + t) * startTangent
               + (-two * cubed + three * squared) * end
               + (cubed - squared) * endTangent;
    }
}
