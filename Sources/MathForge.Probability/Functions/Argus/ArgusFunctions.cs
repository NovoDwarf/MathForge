using MathForge.Characteristics.Moments;
using MathForge.Numerical.Integration;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Integers;

namespace MathForge.Functions.Argus;

public sealed class ArgusFunctions
{
    private const int IntegrationSteps = 2048;
    private const int QuantileIterations = 1100;
    private const double MaximumExtent = 16.0;

    private readonly double _extent;
    private readonly double _ratio;

    private readonly double _normalization;
    private readonly double _logNormalization;
    private readonly double _logScale;
    private readonly double _logRatio;

    private readonly double _meanDeficit;
    private readonly double _deficitVariance;
    private readonly double _deficitDeviation;

    private readonly UnivariateMoments<double> _moments;

    public ArgusFunctions(double chi, double scale)
    {
        MathArgumentException.ThrowIfNotFinite(chi);
        MathArgumentException.ThrowIfNegative(chi);

        MathArgumentException.ThrowIfNotFinite(scale);
        MathArgumentException.ThrowIfNegativeOrZero(scale);

        Chi = chi;
        Scale = scale;

        _extent = Math.Min(chi, MaximumExtent);

        _ratio = chi <= MaximumExtent
            ? 1.0
            : MaximumExtent / chi;

        _logScale = Math.Log(scale);
        _logRatio = Math.Log(_ratio);

        _normalization = Integrate(Weight, 0.0, 1.0);
        _logNormalization = Math.Log(_normalization);

        _meanDeficit = Expectation(NormalizedDeficit);

        _deficitVariance = DeficitCentralMoment(2);
        _deficitDeviation = Math.Sqrt(_deficitVariance);

        StandardDeviation = (Scale * _ratio) * _ratio * _deficitDeviation;

        _moments = CalculateMomentsCore();
    }

    public double Chi { get; }

    public double Scale { get; }

    public double Minimum => 0.0;

    public double Maximum => Scale;

    public double StandardDeviation { get; }

    public bool IsLimit => Chi == 0.0;

    public double Mode
    {
        get
        {
            double u2;

            if (Chi <= 1.0)
            {
                var a = Chi * Chi;

                u2 = 2.0 /
                    (a + 2.0 + Math.Sqrt(a * a + 4.0));
            }
            else
            {
                var inverse = 1.0 / Chi;
                var b = inverse * inverse;

                u2 = 2.0 * b /
                    (1.0 + 2.0 * b
                     + Math.Sqrt(1.0 + 4.0 * b * b));
            }

            return Scale * Math.Sqrt(1.0 - u2);
        }
    }

    #region Probability Functions

    public double ProbabilityDensity(double x)
    {
        return Math.Exp(LogProbabilityDensity(x));
    }

    public double LogProbabilityDensity(double x)
    {
        if (double.IsNaN(x))
            return double.NaN;

        if (x <= Minimum || x >= Maximum)
            return double.NegativeInfinity;

        var y = x / Scale;
        var u = TransformToU(x);

        var z = Chi * u;

        return Math.Log(y)
               + Math.Log(u)
               - 0.5 * z * z
               - 3.0 * _logRatio
               - _logNormalization
               - _logScale;
    }

    public double CumulativeDistribution(double x)
    {
        return Math.Exp(LogCumulativeDistribution(x));
    }

    public double LogCumulativeDistribution(double x)
    {
        if (double.IsNaN(x))
            return double.NaN;

        if (x <= Minimum)
            return double.NegativeInfinity;

        if (x >= Maximum)
            return 0.0;

        return LogCumulativeFromT(TransformToT(x));
    }

    public double Quantile(double p)
    {
        MathArgumentException.ThrowIfNotFinite(p);
        MathArgumentException.ThrowIfNegative(p);
        MathArgumentException.ThrowIfGreaterThan(p, 1.0);

        switch (p)
        {
            case 0.0: return Minimum;
            case 1.0: return Maximum;
        }

        if (IsLimit)
            return LimitQuantile(p);

        var useSurvival = p > 0.5;
        var target = useSurvival
            ? double.LogP1(-p)
            : Math.Log(p);

        var low = 0.0;
        var high = 1.0;

        for (var i = 0; i < QuantileIterations; i++)
        {
            var middle = low + (high - low) * 0.5;

            if (middle == low || middle == high)
                break;

            if (useSurvival)
            {
                var logSurvival = LogSurvivalFromT(middle);

                if (logSurvival < target)
                    low = middle;
                else
                    high = middle;
            }
            else
            {
                var logCumulative = LogCumulativeFromT(middle);

                if (logCumulative > target)
                    low = middle;
                else
                    high = middle;
            }
        }

        return TransformFromT(low + (high - low) * 0.5);
    }

    #endregion

    #region Reliability

    public double SurvivalFunction(double x)
    {
        return Math.Exp(LogSurvivalFunction(x));
    }

    public double LogSurvivalFunction(double x)
    {
        if (double.IsNaN(x))
            return double.NaN;

        if (x <= Minimum)
            return 0.0;

        if (x >= Maximum)
            return double.NegativeInfinity;

        return LogSurvivalFromT(TransformToT(x));
    }

    public double HazardFunction(double x)
    {
        return Math.Exp(LogHazardFunction(x));
    }

    public double LogHazardFunction(double x)
    {
        if (double.IsNaN(x) || x > Maximum)
            return double.NaN;

        if (x == Maximum)
            return double.PositiveInfinity;

        if (x <= Minimum)
            return double.NegativeInfinity;

        return LogProbabilityDensity(x) - LogSurvivalFunction(x);
    }

    public double CumulativeHazardFunction(double x)
    {
        return -LogSurvivalFunction(x);
    }

    #endregion

    #region Moments

    public UnivariateMoments<double> CalculateMoments()
    {
        return _moments;
    }

    public double RawMoment(int order)
    {
        MathArgumentException.ThrowIfNegative(order);

        if (order == 0)
            return 1.0;

        if (order == 1)
            return _moments.Mean;

        var normalized = Expectation(t =>
        {
            var y = NormalizedValue(t);
            return IntegerPower.Calculate(y, order);
        });

        if (normalized == 0.0)
            return 0.0;

        return Math.Exp(Math.Log(normalized) + order * _logScale);
    }

    public double CentralMoment(int order)
    {
        MathArgumentException.ThrowIfNegative(order);

        switch (order)
        {
            case 0: return 1.0;
            case 1: return 0.0;
            case 2: return _moments.Variance;
        }

        var moment = DeficitCentralMoment(order);

        if ((order & 1) != 0)
            moment = -moment;

        if (moment == 0.0)
            return 0.0;

        var logMagnitude = Math.Log(Math.Abs(moment)) + order * (_logScale + 2.0 * _logRatio);

        return Math.CopySign(Math.Exp(logMagnitude), moment);
    }

    public double StandardizedMoment(int order)
    {
        MathArgumentException.ThrowIfNegative(order);

        return order switch
        {
            0 => 1.0,
            1 => 0.0,
            2 => 1.0,
            3 => _moments.Skewness,
            4 => _moments.Kurtosis,
            _ => Expectation(t =>
            {
                var z = (_meanDeficit - NormalizedDeficit(t)) / _deficitDeviation;
                return IntegerPower.Calculate(z, order);
            })
        };
    }

    private UnivariateMoments<double> CalculateMomentsCore()
    {
        var ratioSquared = _ratio * _ratio;

        var mean = Scale * Math.FusedMultiplyAdd(-ratioSquared, _meanDeficit, 1.0);
        var variance = StandardDeviation * StandardDeviation;

        var mu3 = DeficitCentralMoment(3);
        var mu4 = DeficitCentralMoment(4);

        var skewness = -mu3 / (_deficitVariance * _deficitDeviation);
        var excessKurtosis = mu4 / (_deficitVariance * _deficitVariance) - 3.0;

        return new(
            mean,
            variance,
            skewness,
            excessKurtosis);
    }

    private double DeficitCentralMoment(int order)
    {
        return Expectation(t =>
        {
            var deficit = NormalizedDeficit(t) - _meanDeficit;
            return IntegerPower.Calculate(deficit, order);
        });
    }

    private double Expectation(Func<double, double> function)
    {
        return Integrate(t => function(t) * Weight(t), 0.0, 1.0) / _normalization;
    }

    #endregion

    #region Transformations

    private double TransformToU(double x)
    {
        var y = x / Scale;

        return Math.Sqrt(((Scale - x) / Scale) * (1.0 + y));
    }

    private double TransformToT(double x)
    {
        return TransformToU(x) / _ratio;
    }

    private double TransformFromT(double t)
    {
        return Scale * NormalizedValue(t);
    }

    private double NormalizedValue(double t)
    {
        var u = _ratio * t;

        return Math.Sqrt(Math.Max(0.0, (1.0 - u) * (1.0 + u)));
    }

    private double NormalizedDeficit(double t)
    {
        return t * t / (1.0 + NormalizedValue(t));
    }

    private static double LimitQuantile(double p)
    {
        var q = Math.Cbrt(1.0 - p);

        return Math.Sqrt(p) * Math.Sqrt((1.0 + q) / (1.0 + q + q * q));
    }

    #endregion

    #region Integration

    private double Weight(double t)
    {
        var z = _extent * t;

        return t * t * Math.Exp(-0.5 * z * z);
    }

    private double LogCumulativeFromT(double t)
    {
        switch (t)
        {
            case <= 0.0: return 0.0;
            case >= 1.0: return double.NegativeInfinity;
            default:
            {
                var integral = Integrate(Weight, t, 1.0);
                return Math.Min(0.0, Math.Log(integral) - _logNormalization);
            }
        }
    }

    private double LogSurvivalFromT(double t)
    {
        switch (t)
        {
            case <= 0.0: return double.NegativeInfinity;
            case >= 1.0: return 0.0;
            default:
            {
                var integral = Integrate(v =>
                {
                    var z = _extent * t * v;
                    return v * v * Math.Exp(-0.5 * z * z);

                }, 0.0, 1.0);

                return Math.Min(0.0, 3.0 * Math.Log(t) + Math.Log(integral) - _logNormalization);
            }
        }
    }

    private static double Integrate(Func<double, double> function, double minimum, double maximum)
    {
        return SimpsonIntegrator.Integrate(function, minimum, maximum, IntegrationSteps);
    }

    #endregion
}