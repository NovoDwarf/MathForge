using System.Numerics;

namespace MathForge.Numerical.Interpolation.Spline;

public class HermiteInterpolation
{
    public static T Interpolate<T>(T start, T end, T startTangent, T endTangent, T t)
        where T : IFloatingPoint<T>
    {
        var two = T.CreateChecked(2);
        var three = T.CreateChecked(3);
        var squared = t * t;
        var cubed = squared * t;

        return (two * cubed - three * squared + T.One) * start
               + (cubed - two * squared + t) * startTangent
               + (-two * cubed + three * squared) * end
               + (cubed - squared) * endTangent;
    }
}
