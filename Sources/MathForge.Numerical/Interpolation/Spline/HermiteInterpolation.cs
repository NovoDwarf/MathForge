using System.Numerics;
using MathForge.Numerics.Constants;

namespace MathForge.Numerical.Interpolation.Spline;

[UsedImplicitly]
public static class HermiteInterpolation
{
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
