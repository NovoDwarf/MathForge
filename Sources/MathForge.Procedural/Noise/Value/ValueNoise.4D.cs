using System.Numerics;
using MathForge.Numerical.Interpolation;
using MathForge.Numerical.Interpolation.Easing;
using MathForge.Numerical.Interpolation.Linear;

namespace MathForge.Noises.Value;

public sealed partial class ValueNoise<T> where T : IFloatingPointIeee754<T>
{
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

        var x000 = LinearInterpolation.Interpolate(u, c0000, c1000);
        var x100 = LinearInterpolation.Interpolate(u, c0100, c1100);
        var x010 = LinearInterpolation.Interpolate(u, c0010, c1010);
        var x110 = LinearInterpolation.Interpolate(u, c0110, c1110);

        var x001 = LinearInterpolation.Interpolate(u, c0001, c1001);
        var x101 = LinearInterpolation.Interpolate(u, c0101, c1101);
        var x011 = LinearInterpolation.Interpolate(u, c0011, c1011);
        var x111 = LinearInterpolation.Interpolate(u, c0111, c1111);

        var y00 = LinearInterpolation.Interpolate(v, x000, x100);
        var y10 = LinearInterpolation.Interpolate(v, x010, x110);
        var y01 = LinearInterpolation.Interpolate(v, x001, x101);
        var y11 = LinearInterpolation.Interpolate(v, x011, x111);

        var z0 = LinearInterpolation.Interpolate(s, y00, y10);
        var z1 = LinearInterpolation.Interpolate(s, y01, y11);

        var value = LinearInterpolation.Interpolate(t, z0, z1);

        return Output(value);
    }
}