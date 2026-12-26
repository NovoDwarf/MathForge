using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Numerical.Interpolation.Easing;
using MathForge.Numerical.Interpolation.Linear;
using MathForge.Numerics.Constants;

namespace MathForge.Noise.Gradient.Perlin;

public sealed partial class PerlinNoise<T>
    where T : IFloatingPointIeee754<T>
{
    /// <summary>Evaluates the noise field at the supplied 4D coordinates.</summary>
    public T Sample(T x, T y, T z, T w)
    {
        ApplyInput(ref x, ref y, ref z, ref w);

        var ix = GetCell(ref x);
        var iy = GetCell(ref y);
        var iz = GetCell(ref z);
        var iw = GetCell(ref w);

        var u = Smootherstep.Calculate(x);
        var v = Smootherstep.Calculate(y);
        var s = Smootherstep.Calculate(z);
        var t = Smootherstep.Calculate(w);

        var a = _permutation[ix] + iy;
        var b = _permutation[ix + 1] + iy;

        var aa = _permutation[a] + iz;
        var ab = _permutation[a + 1] + iz;
        var ba = _permutation[b] + iz;
        var bb = _permutation[b + 1] + iz;

        var aaa = _permutation[aa] + iw;
        var aab = _permutation[aa + 1] + iw;
        var aba = _permutation[ab] + iw;
        var abb = _permutation[ab + 1] + iw;

        var baa = _permutation[ba] + iw;
        var bab = _permutation[ba + 1] + iw;
        var bba = _permutation[bb] + iw;
        var bbb = _permutation[bb + 1] + iw;

        var x1 = x - T.One;
        var y1 = y - T.One;
        var z1 = z - T.One;
        var w1 = w - T.One;

        var c0000 = Grad(_permutation[aaa], x, y, z, w);
        var c1000 = Grad(_permutation[baa], x1, y, z, w);

        var c0100 = Grad(_permutation[aba], x, y1, z, w);
        var c1100 = Grad(_permutation[bba], x1, y1, z, w);

        var c0010 = Grad(_permutation[aab], x, y, z1, w);
        var c1010 = Grad(_permutation[bab], x1, y, z1, w);

        var c0110 = Grad(_permutation[abb], x, y1, z1, w);
        var c1110 = Grad(_permutation[bbb], x1, y1, z1, w);

        var c0001 = Grad(_permutation[aaa + 1], x, y, z, w1);
        var c1001 = Grad(_permutation[baa + 1], x1, y, z, w1);

        var c0101 = Grad(_permutation[aba + 1], x, y1, z, w1);
        var c1101 = Grad(_permutation[bba + 1], x1, y1, z, w1);

        var c0011 = Grad(_permutation[aab + 1], x, y, z1, w1);
        var c1011 = Grad(_permutation[bab + 1], x1, y, z1, w1);

        var c0111 = Grad(_permutation[abb + 1], x, y1, z1, w1);
        var c1111 = Grad(_permutation[bbb + 1], x1, y1, z1, w1);
        
        var x000 = LinearInterpolation.Interpolate(c0000, c1000, u);
        var x100 = LinearInterpolation.Interpolate(c0100, c1100, u);
        var x010 = LinearInterpolation.Interpolate(c0010, c1010, u);
        var x110 = LinearInterpolation.Interpolate(c0110, c1110, u);

        var x001 = LinearInterpolation.Interpolate(c0001, c1001, u);
        var x101 = LinearInterpolation.Interpolate(c0101, c1101, u);
        var x011 = LinearInterpolation.Interpolate(c0011, c1011, u);
        var x111 = LinearInterpolation.Interpolate(c0111, c1111, u);
        
        var y00 = LinearInterpolation.Interpolate(x000, x100, v);
        var y10 = LinearInterpolation.Interpolate(x010, x110, v);
        var y01 = LinearInterpolation.Interpolate(x001, x101, v);
        var y11 = LinearInterpolation.Interpolate(x011, x111, v);
        
        var z0 = LinearInterpolation.Interpolate(y00, y10, s);
        var z1Value = LinearInterpolation.Interpolate(y01, y11, s);
        
        var value = LinearInterpolation.Interpolate(z0, z1Value, t);

        return ApplyOutput(value, Numbers<T>.Three);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static T Grad(int hash, T x, T y, T z, T w)
    {
        var h = hash & 31;

        var a = h < 24 ? x : y;
        var b = h < 16 ? y : z;
        var c = h < 8 ? z : w;

        return ((h & 1) == 0 ? a : -a)
             + ((h & 2) == 0 ? b : -b)
             + ((h & 4) == 0 ? c : -c);
    }
}