using System.Numerics;
using MathForge.Numerical.Interpolation.Easing;
using MathForge.Numerical.Interpolation.Linear;

namespace MathForge.Noise.Value;

public sealed partial class ValueNoise<T> where T : IFloatingPointIeee754<T>
{
    /// <summary>Evaluates the noise field at the supplied 4D coordinates.</summary>
    public T Sample(T x, T y, T z, T w)
    {
        var ix = GetCell(ref x, _options.Offset.X);
        var iy = GetCell(ref y, _options.Offset.Y);
        var iz = GetCell(ref z, _options.Offset.Z);
        var iw = GetCell(ref w, _options.Offset.W);

        var u = Smootherstep.Calculate(x);
        var v = Smootherstep.Calculate(y);
        var s = Smootherstep.Calculate(z);
        var t = Smootherstep.Calculate(w);

        var iy1 = unchecked(iy + 1);
        var iz1 = unchecked(iz + 1);
        var iw1 = unchecked(iw + 1);

        var a = Hash(_seed, ix);
        var b = Hash(_seed, unchecked(ix + 1));

        var aa = Hash(a, iy);
        var ab = Hash(a, iy1);
        var ba = Hash(b, iy);
        var bb = Hash(b, iy1);

        var aaa = Hash(aa, iz);
        var aab = Hash(aa, iz1);
        var aba = Hash(ab, iz);
        var abb = Hash(ab, iz1);

        var baa = Hash(ba, iz);
        var bab = Hash(ba, iz1);
        var bba = Hash(bb, iz);
        var bbb = Hash(bb, iz1);

        var c0000 = Value(Hash(aaa, iw));
        var c1000 = Value(Hash(baa, iw));

        var c0100 = Value(Hash(aba, iw));
        var c1100 = Value(Hash(bba, iw));

        var c0010 = Value(Hash(aab, iw));
        var c1010 = Value(Hash(bab, iw));

        var c0110 = Value(Hash(abb, iw));
        var c1110 = Value(Hash(bbb, iw));

        var c0001 = Value(Hash(aaa, iw1));
        var c1001 = Value(Hash(baa, iw1));

        var c0101 = Value(Hash(aba, iw1));
        var c1101 = Value(Hash(bba, iw1));

        var c0011 = Value(Hash(aab, iw1));
        var c1011 = Value(Hash(bab, iw1));

        var c0111 = Value(Hash(abb, iw1));
        var c1111 = Value(Hash(bbb, iw1));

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
        var z1 = LinearInterpolation.Interpolate(y01, y11, s);

        var value = LinearInterpolation.Interpolate(z0, z1, t);

        return Output(value);
    }
}