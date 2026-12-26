using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Numerics;
using MathForge.Numerics.Constants;

namespace MathForge.Noise.Gradient.OpenSimplex;

public sealed partial class OpenSimplexNoise<T> where T : IFloatingPointIeee754<T>
{
    private const long SeedOffset4D = 0xE83DC3E0DA7164DL;

    private const int NGrads4DExponent = 9;
    private const int NGrads4D = 1 << NGrads4DExponent;

    private const double Normalizer4D = 0.0220065933241897;

    private const double Skew4DConstant = -0.138196601125011;
    private const double Unskew4DConstant = 0.309016994374947;
    private const double LatticeStep4DConstant = 0.2;

    private static readonly T Skew4D = T.CreateChecked(Skew4DConstant);
    private static readonly T Unskew4D = T.CreateChecked(Unskew4DConstant);
    private static readonly T LatticeStep4D = T.CreateChecked(LatticeStep4DConstant);
    private static readonly T Rsquared4D = T.CreateChecked(0.6);
    private static readonly T StartingLatticeFactor4D = T.CreateChecked(1.25);
    private static readonly T ScoreFactor4D = T.CreateChecked(-1.0 / Unskew4DConstant);
    private static readonly T LatticeUnskewStep4D = T.CreateChecked(LatticeStep4DConstant * 4 * Unskew4DConstant);

    // Orientation coefficients.

    private static readonly T Orthogonalizer4D = T.CreateChecked(-0.21132486540518699998);
    private static readonly T Root3Over6_4D = T.CreateChecked(0.28867513459481294226);
    private static readonly T NegativeRoot3Over3_4D = T.CreateChecked(-0.57735026918962599998);
    private static readonly T NegativeRoot3Over2_4D = T.CreateChecked(-0.866025403784439);
    private static readonly T Root5Over10_4D = T.CreateChecked(0.2236067977499788);
    private static readonly T NegativeOneSixth4D = T.CreateChecked(-1.0 / 6.0);

    /// <summary>Evaluates the noise field at the supplied 4D coordinates.</summary>
    public T Sample(T x, T y, T z, T w)
    {
        ApplyInput(ref x, ref y, ref z, ref w);

        var value = _options.Type4D switch
        {
            OpenSimplexNoise4DType.Unskewed => Noise4_UnskewedBase(_seed, x, y, z, w),
            OpenSimplexNoise4DType.ImproveXYZ => Noise4_ImproveXYZ(_seed, x, y, z, w),
            OpenSimplexNoise4DType.ImproveXYZ_ImproveXZ => Noise4_ImproveXYZ_ImproveXZ(_seed, x, y, z, w),
            OpenSimplexNoise4DType.ImproveXYZ_ImproveXY => Noise4_ImproveXYZ_ImproveXY(_seed, x, y, z, w),
            OpenSimplexNoise4DType.Fallback => Noise4_Fallback(_seed, x, y, z, w),
            _ => throw new ArgumentOutOfRangeException(nameof(_options.Type4D))
        };

        return ApplyOutput(value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static T Noise4_ImproveXYZ_ImproveXY(ulong seed, T x, T y, T z, T w)
    {
        var xy = x + y;

        var s2 = xy * Orthogonalizer4D;
        var zz = z * Root3Over6_4D;
        var ww = w * Root5Over10_4D;

        var xr = x + (zz + ww + s2);
        var yr = y + (zz + ww + s2);

        var zr = xy * NegativeRoot3Over3_4D + (zz + ww);
        var wr = z * NegativeRoot3Over2_4D + ww;

        return Noise4_UnskewedBase(seed, xr, yr, zr, wr);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static T Noise4_ImproveXYZ_ImproveXZ(ulong seed, T x, T y, T z, T w)
    {
        var xz = x + z;

        var s2 = xz * Orthogonalizer4D;
        var yy = y * Root3Over6_4D;
        var ww = w * Root5Over10_4D;

        var xr = x + (yy + ww + s2);
        var zr = z + (yy + ww + s2);

        var yr = xz * NegativeRoot3Over3_4D + (yy + ww);
        var wr = y * NegativeRoot3Over2_4D + ww;

        return Noise4_UnskewedBase(seed, xr, yr, zr, wr);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static T Noise4_ImproveXYZ(ulong seed, T x, T y, T z, T w)
    {
        var xyz = x + y + z;

        var ww = w * Root5Over10_4D;
        var s2 = xyz * NegativeOneSixth4D + ww;

        var xs = x + s2;
        var ys = y + s2;
        var zs = z + s2;
        var ws = -Half * xyz + ww;

        return Noise4_UnskewedBase(seed, xs, ys, zs, ws);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static T Noise4_Fallback(ulong seed, T x, T y, T z, T w)
    {
        var s = Skew4D * (x + y + z + w);

        var xs = x + s;
        var ys = y + s;
        var zs = z + s;
        var ws = w + s;

        return Noise4_UnskewedBase(seed, xs, ys, zs, ws);
    }

    private static T Noise4_UnskewedBase(ulong seed, T xs, T ys, T zs, T ws)
    {
        unchecked
        {
            var xFloor = T.Floor(xs);
            var yFloor = T.Floor(ys);
            var zFloor = T.Floor(zs);
            var wFloor = T.Floor(ws);

            var xsb = int.CreateChecked(xFloor);
            var ysb = int.CreateChecked(yFloor);
            var zsb = int.CreateChecked(zFloor);
            var wsb = int.CreateChecked(wFloor);

            var xsi = xs - xFloor;
            var ysi = ys - yFloor;
            var zsi = zs - zFloor;
            var wsi = ws - wFloor;

            var siSum = xsi + ysi + zsi + wsi;
            var startingLattice = int.CreateChecked(siSum * StartingLatticeFactor4D);

            startingLattice = Math.Clamp(startingLattice, 0, 4);

            seed = unchecked(seed + (ulong)startingLattice * (ulong)SeedOffset4D);

            var startingLatticeOffset = T.CreateChecked(startingLattice) * -LatticeStep4D;

            xsi += startingLatticeOffset;
            ysi += startingLatticeOffset;
            zsi += startingLatticeOffset;
            wsi += startingLatticeOffset;

            var ssi = (siSum + startingLatticeOffset * Four) * Unskew4D;
            
            var xsvp = xsb * PrimeX;
            var ysvp = ysb * PrimeY;
            var zsvp = zsb * PrimeZ;
            var wsvp = wsb * PrimeW;

            var value = T.Zero;
            
            for (var i = 0; ; i++)
            {
                var score0 = T.One + ssi * ScoreFactor4D;

                if (NumericUtils.GreaterThanOrEqual(xsi, ysi) && NumericUtils.GreaterThanOrEqual(xsi, zsi) &&
                    NumericUtils.GreaterThanOrEqual(xsi, wsi) && NumericUtils.GreaterThanOrEqual(xsi, score0))
                {
                    xsvp += PrimeX;

                    xsi -= T.One;
                    ssi -= Unskew4D;
                }
                else if (NumericUtils.GreaterThan(ysi, xsi) && NumericUtils.GreaterThanOrEqual(ysi, zsi) &&
                    NumericUtils.GreaterThanOrEqual(ysi, wsi) && NumericUtils.GreaterThanOrEqual(ysi, score0))
                {
                    ysvp += PrimeY;

                    ysi -= T.One;
                    ssi -= Unskew4D;
                }
                else if (NumericUtils.GreaterThan(zsi, xsi) && NumericUtils.GreaterThan(zsi, ysi) &&
                    NumericUtils.GreaterThanOrEqual(zsi, wsi) && NumericUtils.GreaterThanOrEqual(zsi, score0))
                {
                    zsvp += PrimeZ;

                    zsi -= T.One;
                    ssi -= Unskew4D;
                }
                else if (NumericUtils.GreaterThan(wsi, xsi) && NumericUtils.GreaterThan(wsi, ysi) &&
                    NumericUtils.GreaterThan(wsi, zsi) && NumericUtils.GreaterThanOrEqual(wsi, score0))
                {
                    wsvp += PrimeW;

                    wsi -= T.One;
                    ssi -= Unskew4D;
                }
                
                var dx = xsi + ssi;
                var dy = ysi + ssi;
                var dz = zsi + ssi;
                var dw = wsi + ssi;

                var a = dx * dx + dy * dy + dz * dz + dw * dw;

                if (NumericUtils.LessThan(a, Rsquared4D))
                {
                    a -= Rsquared4D;

                    value += Attenuate(a) * Grad(seed, xsvp, ysvp, zsvp, wsvp, dx, dy, dz, dw);
                }

                if (i == 4)
                    break;
                
                xsi += LatticeStep4D;
                ysi += LatticeStep4D;
                zsi += LatticeStep4D;
                wsi += LatticeStep4D;

                ssi += LatticeUnskewStep4D;

                seed -= SeedOffset4D;

                if (i != startingLattice)
                    continue;
                
                xsvp -= PrimeX;
                ysvp -= PrimeY;
                zsvp -= PrimeZ;
                wsvp -= PrimeW;

                seed += SeedOffset4D * 5;
            }

            return value;
        }
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static T Grad(ulong seed, long xsvp, long ysvp, long zsvp, long wsvp, T dx, T dy, T dz, T dw)
    {
        unchecked
        {
            var hash = unchecked(seed ^ (ulong)xsvp ^ (ulong)ysvp ^ (ulong)zsvp ^ (ulong)wsvp);

            hash *= HashMultiplier;
            hash ^= hash >> (Bits.Bits64 - NGrads4DExponent + 2);

            var gi = (int)hash & ((NGrads4D - 1) << 2);

            return Gradients4D[gi] * dx + Gradients4D[gi | 1] * dy + (Gradients4D[gi | 2] * dz + Gradients4D[gi | 3] * dw);
        }
    }
}