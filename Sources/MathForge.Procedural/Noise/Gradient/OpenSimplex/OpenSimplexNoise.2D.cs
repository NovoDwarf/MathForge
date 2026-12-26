using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Numerics;

namespace MathForge.Noise.Gradient.OpenSimplex;

public sealed partial class OpenSimplexNoise<T> where T : IFloatingPointIeee754<T>
{
    private const int NGrads2DExponent = 7;
    private const int NGrads2D = 1 << NGrads2DExponent;

    private const double Normalizer2D = 0.01001634121365712;

    private const double Skew2DConstant = 0.366025403784439;
    private const double Unskew2DConstant = -0.21132486540518713;
    private const double Root2Over2Constant = 0.7071067811865476;

    private static readonly T Skew2D = T.CreateChecked(Skew2DConstant);
    private static readonly T Unskew2D = T.CreateChecked(Unskew2DConstant);
    private static readonly T Root2Over2 = T.CreateChecked(Root2Over2Constant);
    private static readonly T ImproveXFactor2D = T.CreateChecked(Root2Over2Constant * (1 + 2 * Skew2DConstant));
    private static readonly T UnskewOffset2D = T.CreateChecked(1 + Unskew2DConstant);
    private static readonly T DiagonalOffset2D = T.CreateChecked(1 + 2 * Unskew2DConstant);
    private static readonly T AttenuationFactor2D = T.CreateChecked(2 * (1 + 2 * Unskew2DConstant) * (1 / Unskew2DConstant + 2));
    private static readonly T AttenuationBias2D = T.CreateChecked(-2 * (1 + 2 * Unskew2DConstant) * (1 + 2 * Unskew2DConstant));

    /// <summary>Evaluates the noise field at the supplied 2D coordinates.</summary>
    public T Sample(T x, T y)
    {
        ApplyInput(ref x, ref y);

        var value = _options.Type2D switch
        {
            OpenSimplexNoise2DType.Unskewed => Noise2_UnskewedBase(_seed, x, y),
            OpenSimplexNoise2DType.ImproveX => Noise2_ImproveX(_seed, x, y),
            _ => Noise2(_seed, x, y)
        };

        return ApplyOutput(value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static T Noise2(ulong seed, T x, T y)
    {
        var s = Skew2D * (x + y);

        var xs = x + s;
        var ys = y + s;

        return Noise2_UnskewedBase(seed, xs, ys);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static T Noise2_ImproveX(ulong seed, T x, T y)
    {
        var xx = x * Root2Over2;
        var yy = y * ImproveXFactor2D;

        return Noise2_UnskewedBase(seed, yy + xx, yy - xx);
    }

    private static T Noise2_UnskewedBase(ulong seed, T xs, T ys)
    {
        unchecked
        {
            var xFloor = T.Floor(xs);
            var yFloor = T.Floor(ys);

            var xsb = int.CreateChecked(xFloor);
            var ysb = int.CreateChecked(yFloor);

            var xi = xs - xFloor;
            var yi = ys - yFloor;

            var xsbp = xsb * PrimeX;
            var ysbp = ysb * PrimeY;

            var t = (xi + yi) * Unskew2D;

            var dx0 = xi + t;
            var dy0 = yi + t;

            var value = T.Zero;
            
            var a0 = Half - dx0 * dx0 - dy0 * dy0;

            if (NumericUtils.GreaterThan(a0, T.Zero))
                value = Attenuate(a0) * Grad(seed, xsbp, ysbp, dx0, dy0);
            
            var a1 = AttenuationFactor2D * t + (AttenuationBias2D + a0);

            if (NumericUtils.GreaterThan(a1, T.Zero))
            {
                var dx1 = dx0 - DiagonalOffset2D;
                var dy1 = dy0 - DiagonalOffset2D;

                value += Attenuate(a1) * Grad(seed, xsbp + PrimeX, ysbp + PrimeY, dx1, dy1);
            }

            if (NumericUtils.GreaterThan(dy0, dx0))
            {
                var dx2 = dx0 - Unskew2D;
                var dy2 = dy0 - UnskewOffset2D;

                var a2 = Half - dx2 * dx2 - dy2 * dy2;

                if (NumericUtils.GreaterThan(a2, T.Zero))
                    value += Attenuate(a2) * Grad(seed, xsbp, ysbp + PrimeY, dx2, dy2);
            }
            else
            {
                var dx2 = dx0 - UnskewOffset2D;
                var dy2 = dy0 - Unskew2D;

                var a2 = Half - dx2 * dx2 - dy2 * dy2;

                if (NumericUtils.GreaterThan(a2, T.Zero))
                    value += Attenuate(a2) * Grad(seed, xsbp + PrimeX, ysbp, dx2, dy2);
            }

            return value;
        }
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static T Grad(ulong seed, long xsvp, long ysvp, T dx, T dy)
    {
        unchecked
        {
            var hash = unchecked(seed ^ (ulong)xsvp ^ (ulong)ysvp);
            hash *= HashMultiplier;
            hash ^= hash >> (64 - NGrads2DExponent + 1);

            var gi = (int)hash & ((NGrads2D - 1) << 1);

            return Gradients2D[gi] * dx + Gradients2D[gi | 1] * dy;
        }
    }
}