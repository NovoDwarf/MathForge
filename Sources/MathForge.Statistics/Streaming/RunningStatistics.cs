using System.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Statistics.Streaming;

/// <summary>
/// Online centered moments with pairwise merging. Undefined statistics return NaN.
/// </summary>
/// <remarks>
/// Half and Single observations are accumulated in double precision. The mean is
/// compensated to retain increments below its precision. A scaled
/// second moment keeps large intermediate sums from overflowing when the final
/// variance or standard deviation is representable.
/// </remarks>
public sealed class RunningStatistics<T> where T : IFloatingPointIeee754<T>
{
    private static readonly bool UseWideAccumulator = typeof(T) == typeof(Half) || typeof(T) == typeof(float);

    private Moments<T> _moments = new(T.Zero);
    private Moments<double> _wideMoments = new(0);

    /// <summary>Number of observations.</summary>
    public long Count { get; private set; }

    /// <summary>Arithmetic mean.</summary>
    public T Mean => Count == 0 ? T.NaN : UseWideAccumulator
        ? T.CreateChecked(_wideMoments.Mean) : _moments.Mean;

    /// <summary>Variance with divisor n.</summary>
    public T PopulationVariance => Count == 0 ? T.NaN : Variance(Count);

    /// <summary>Variance with divisor n minus one.</summary>
    public T SampleVariance => Count < 2 ? T.NaN : Variance(Count - 1);

    /// <summary>Square root of the population variance.</summary>
    public T PopulationStandardDeviation => Count == 0 ? T.NaN : StandardDeviation(Count);

    /// <summary>Square root of the sample variance.</summary>
    public T SampleStandardDeviation => Count < 2 ? T.NaN : StandardDeviation(Count - 1);

    /// <summary>Updates the moments with one finite observation.</summary>
    public void Add(T value)
    {
        MathGuard.ThrowIfNotFinite(value);

        var count = checked(Count + 1);
       
        if (UseWideAccumulator)
            _wideMoments.Merge(new Moments<double>(double.CreateChecked(value)), Count, 1, count);
        else
            _moments.Merge(new Moments<T>(value), Count, 1, count);

        Count = count;
    }

    /// <summary>Combines the moments of two disjoint samples.</summary>
    public void Merge(RunningStatistics<T> other)
    {
        MathGuard.ThrowIfNull(other);

        if (other.Count == 0)
            return;

        var total = checked(Count + other.Count);

        if (UseWideAccumulator)
            _wideMoments.Merge(other._wideMoments, Count, other.Count, total);
        else
            _moments.Merge(other._moments, Count, other.Count, total);

        Count = total;
    }

    private T Variance(long divisor) => UseWideAccumulator
        ? T.CreateChecked(_wideMoments.Variance(divisor))
        : _moments.Variance(divisor);

    private T StandardDeviation(long divisor) => UseWideAccumulator
        ? T.CreateChecked(_wideMoments.StandardDeviation(divisor))
        : _moments.StandardDeviation(divisor);

    private struct Moments<TNumber>(TNumber mean) where TNumber : IFloatingPointIeee754<TNumber>
    {
        public TNumber Mean = mean;

        // The centered sum of squares is M2 * 2^(2 * exponent).
        private TNumber _m2 = TNumber.Zero;
        private int _exponent;
        private TNumber _meanResidual = TNumber.Zero;

        public readonly TNumber Variance(long divisor)
            => TNumber.ScaleB(_m2 / TNumber.CreateChecked(divisor), 2 * _exponent);

        public readonly TNumber StandardDeviation(long divisor)
            => TNumber.ScaleB(TNumber.Sqrt(_m2 / TNumber.CreateChecked(divisor)), _exponent);

        public void Merge(Moments<TNumber> other, long leftCount, long rightCount, long total)
        {
            if (leftCount == 0)
            {
                this = other;
                return;
            }

            var left = TNumber.CreateChecked(leftCount);
            var right = TNumber.CreateChecked(rightCount);
            var count = TNumber.CreateChecked(total);
            var fraction = right / count;
            var leftFraction = left / count;
            var delta = (other.Mean - Mean) + (other._meanResidual - _meanResidual);

            // Opposite-sign finite means can have a difference outside the type's range.
            var halfDelta = !TNumber.IsFinite(delta);
          
            if (halfDelta)
            {
                delta = TNumber.ScaleB(other.Mean, -1) - TNumber.ScaleB(Mean, -1) + (TNumber.ScaleB(other._meanResidual, -1) - TNumber.ScaleB(_meanResidual, -1));

                var leftMean = leftFraction * Mean;
                var rightMean = fraction * other.Mean;
                var residual = TNumber.FusedMultiplyAdd(leftFraction, Mean, -leftMean)
                    + TNumber.FusedMultiplyAdd(fraction, other.Mean, -rightMean)
                    + leftFraction * _meanResidual + fraction * other._meanResidual;
                SetMean(leftMean, rightMean, residual);
            }
            else
            {
                // Add the smaller group's contribution to the larger group's mean.
                // Keep its rounding residual: at a large offset an increment can
                // be below one ULP even when the centered second moment is measurable.
                var baseMean = leftCount >= rightCount ? Mean : other.Mean;
                var baseResidual = leftCount >= rightCount ? _meanResidual : other._meanResidual;
                var weight = leftCount >= rightCount ? fraction : -leftFraction;
                var increment = delta * weight;
                SetMean(baseMean, increment, baseResidual + TNumber.FusedMultiplyAdd(delta, weight, -increment));
            }

            if (other._m2 != TNumber.Zero)
                AddScaled(other._m2, other._exponent);

            if (delta == TNumber.Zero)
                return;

            var deltaExponent = TNumber.ILogB(TNumber.Abs(delta));
            var scaledDelta = TNumber.ScaleB(delta, -deltaExponent);

            // Chan's correction, formed in scaled units before squaring.
            var correction = scaledDelta * scaledDelta * (left * fraction);
            AddScaled(correction, deltaExponent + (halfDelta ? 1 : 0));
        }

        private void SetMean(TNumber first, TNumber second, TNumber residual)
        {
            var (sum, error) = SumWithError(first, second);
            (Mean, _meanResidual) = SumWithError(sum, error + residual);
        }

        private static (TNumber Sum, TNumber Error) SumWithError(TNumber first, TNumber second)
        {
            var sum = first + second;
            var virtualSecond = sum - first;
            return (sum, (first - (sum - virtualSecond)) + (second - virtualSecond));
        }

        private void AddScaled(TNumber value, int exponent)
        {
            if (_m2 == TNumber.Zero)
            {
                _m2 = value;
                _exponent = exponent;
                return;
            }

            if (exponent > _exponent)
            {
                _m2 = TNumber.ScaleB(_m2, 2 * (_exponent - exponent)) + value;
                _exponent = exponent;
            }
            else
                _m2 += TNumber.ScaleB(value, 2 * (exponent - _exponent));
        }
    }
}
