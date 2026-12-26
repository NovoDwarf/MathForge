using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Numerics;
using MathForge.Numerics.Constants;

namespace MathForge.Noise.Gradient.OpenSimplex;

public sealed partial class OpenSimplexNoise<T> where T : IFloatingPointIeee754<T>
{
    private const int NGrads3DExponent = 8;
    private const int NGrads3D = 1 << NGrads3DExponent;

    private const double Normalizer3D = 0.07969837668935331;
    private const ulong SeedFlip3D = 0xAD2AB84D169129D7UL;
    
    private static readonly T Root3Over3 = T.CreateChecked(0.577350269189626);
    private static readonly T FallbackRotate3D = T.CreateChecked(2.0 / 3.0);
    private static readonly T Rotate3DOrthogonalizer = T.CreateChecked(Unskew2DConstant);
    private static readonly T Rsquared3D = T.CreateChecked(0.6);

    private static readonly T ThreeQuarters3D = Fractions<T>.ThreeQuarters;

    /// <summary>Evaluates the noise field at the supplied 3D coordinates.</summary>
    public T Sample(T x, T y, T z)
    {
        ApplyInput(ref x, ref y, ref z);

        var value = _options.Type3D switch
        {
            OpenSimplexNoise3DType.Unrotated => Noise3_UnrotatedBase(_seed, x, y, z),
            OpenSimplexNoise3DType.ImproveXY => Noise3_ImproveXY(_seed, x, y, z),
            OpenSimplexNoise3DType.ImproveXZ => Noise3_ImproveXZ(_seed, x, y, z),
            _ => Noise3_Fallback(_seed, x, y, z)
        };

        return ApplyOutput(value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static T Noise3_ImproveXY(ulong seed, T x, T y, T z)
    {
        var xy = x + y;
        var s2 = xy * Rotate3DOrthogonalizer;
        var zz = z * Root3Over3;

        var xr = x + s2 + zz;
        var yr = y + s2 + zz;
        var zr = xy * -Root3Over3 + zz;

        return Noise3_UnrotatedBase(seed, xr, yr, zr);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static T Noise3_ImproveXZ(ulong seed, T x, T y, T z)
    {
        var xz = x + z;
        var s2 = xz * Rotate3DOrthogonalizer;
        var yy = y * Root3Over3;

        var xr = x + s2 + yy;
        var zr = z + s2 + yy;
        var yr = xz * -Root3Over3 + yy;

        return Noise3_UnrotatedBase(seed, xr, yr, zr);
    }

    /// <summary>Samples the three-dimensional lattice using the fallback orientation.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T Noise3_Fallback(ulong seed, T x, T y, T z)
    {
        var r = FallbackRotate3D * (x + y + z);

        var xr = r - x;
        var yr = r - y;
        var zr = r - z;

        return Noise3_UnrotatedBase(seed, xr, yr, zr);
    }

    private static T Noise3_UnrotatedBase(ulong seed, T xr, T yr, T zr)
    {
        unchecked
        {
            var xRound = T.Round(xr, MidpointRounding.AwayFromZero);
            var yRound = T.Round(yr, MidpointRounding.AwayFromZero);
            var zRound = T.Round(zr, MidpointRounding.AwayFromZero);

            var xrb = int.CreateChecked(xRound);
            var yrb = int.CreateChecked(yRound);
            var zrb = int.CreateChecked(zRound);

            var xri = xr - xRound;
            var yri = yr - yRound;
            var zri = zr - zRound;

            var xNSign = NumericUtils.LessThan(xri, T.Zero) ? 1 : -1;
            var yNSign = NumericUtils.LessThan(yri, T.Zero) ? 1 : -1;
            var zNSign = NumericUtils.LessThan(zri, T.Zero) ? 1 : -1;

            var xSign = T.CreateChecked(xNSign);
            var ySign = T.CreateChecked(yNSign);
            var zSign = T.CreateChecked(zNSign);

            var ax0 = T.Abs(xri);
            var ay0 = T.Abs(yri);
            var az0 = T.Abs(zri);

            var xrbp = xrb * PrimeX;
            var yrbp = yrb * PrimeY;
            var zrbp = zrb * PrimeZ;

            var value = T.Zero;

            var a = Rsquared3D - xri * xri - (yri * yri + zri * zri);

            for (var l = 0; ; l++)
            {
                if (NumericUtils.GreaterThan(a, T.Zero))
                    value += Attenuate(a) * Grad(seed, xrbp, yrbp, zrbp, xri, yri, zri);

                if (NumericUtils.GreaterThanOrEqual(ax0, ay0) && NumericUtils.GreaterThanOrEqual(ax0, az0))
                {
                    var b = a + ax0 + ax0;

                    if (NumericUtils.GreaterThan(b, T.One))
                    {
                        b -= T.One;
                        value += Attenuate(b) * Grad(seed, xrbp - xNSign * PrimeX, yrbp, zrbp, xri + xSign, yri, zri);
                    }
                }
                else if (NumericUtils.GreaterThan(ay0, ax0) && NumericUtils.GreaterThanOrEqual(ay0, az0))
                {
                    var b = a + ay0 + ay0;

                    if (NumericUtils.GreaterThan(b, T.One))
                    {
                        b -= T.One;
                        value += Attenuate(b) * Grad(seed, xrbp, yrbp - yNSign * PrimeY, zrbp, xri, yri + ySign, zri);
                    }
                }
                else
                {
                    var b = a + az0 + az0;

                    if (NumericUtils.GreaterThan(b, T.One))
                    {
                        b -= T.One;
                        value += Attenuate(b) * Grad(seed, xrbp, yrbp, zrbp - zNSign * PrimeZ, xri, yri, zri + zSign);
                    }
                }

                if (l == 1)
                    break;

                ax0 = Half - ax0;
                ay0 = Half - ay0;
                az0 = Half - az0;

                xri = xSign * ax0;
                yri = ySign * ay0;
                zri = zSign * az0;

                a += ThreeQuarters3D - ax0 - (ay0 + az0);

                xrbp += (xNSign >> 1) & PrimeX;
                yrbp += (yNSign >> 1) & PrimeY;
                zrbp += (zNSign >> 1) & PrimeZ;

                xNSign = -xNSign;
                yNSign = -yNSign;
                zNSign = -zNSign;

                xSign = -xSign;
                ySign = -ySign;
                zSign = -zSign;

                seed ^= SeedFlip3D;
            }

            return value;
        }
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static T Grad(ulong seed, long xrvp, long yrvp, long zrvp, T dx, T dy, T dz)
    {
        unchecked
        {
            var hash = unchecked(seed ^ (ulong)xrvp ^ (ulong)yrvp ^ (ulong)zrvp);
            hash *= HashMultiplier;
            hash ^= hash >> (Bits.Bits64 - NGrads3DExponent + 2);

            var gi = (int)hash & ((NGrads3D - 1) << 2);

            return Gradients3D[gi] * dx + Gradients3D[gi | 1] * dy + Gradients3D[gi | 2] * dz;
        }
    }
}