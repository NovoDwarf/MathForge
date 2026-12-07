using MathForge.Characteristics.Moments;
using MathForge.Intervals;
using MathForge.Numerical.Functions;
using MathForge.Numerical.Functions.Specials.Beta;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Integers;

namespace MathForge.Functions.Beta;

public sealed class BetaFunctions
{
    private const int QuantileIterations = 1100;

    private readonly double _logBeta;
    private readonly double _mean;
    private readonly double _complementaryMean;
    private readonly double _inverseConcentration;

    public BetaFunctions(double alpha, double beta)
    {
        MathArgumentException.ThrowIfNotFinite(alpha);
        MathArgumentException.ThrowIfNegativeOrZero(alpha);

        MathArgumentException.ThrowIfNotFinite(beta);
        MathArgumentException.ThrowIfNegativeOrZero(beta);

        Alpha = alpha;
        Beta = beta;

        _logBeta = LogBetaFunction.Calculate(alpha, beta);

        if (!double.IsFinite(_logBeta))
        {
            throw new ArithmeticException("Failed to evaluate the logarithmic Beta function.");
        }

        _mean = ShapeRatio(alpha, beta);
        _complementaryMean = ShapeRatio(beta, alpha);
        _inverseConcentration = CalculateInverseConcentration(alpha, beta);

        StandardDeviation = Math.Sqrt(_mean) * Math.Sqrt(_complementaryMean) * Math.Sqrt(_inverseConcentration);
        Moments = CalculateMoments();
    }

    public double Alpha { get; }

    public double Beta { get; }

    public double Mean => _mean;

    public double ComplementaryMean => _complementaryMean;

    public double InverseConcentration => _inverseConcentration;

    public double StandardDeviation { get; }

    public UnivariateMoments<double> Moments { get; }

    public bool IsUniform =>
        Alpha == 1.0 && Beta == 1.0;

    public bool IsSymmetric => Alpha == Beta;

    public double InteriorMode =>
        Alpha > 1.0 && Beta > 1.0
            ? ShapeRatio(Alpha - 1.0, Beta - 1.0)
            : double.NaN;

    public double DifferentialEntropy
    {
        get
        {
            if (IsUniform)
                return 0.0;

            var sum = Alpha + Beta;

            return _logBeta
                   - (Alpha - 1.0) * DigammaFunction.Calculate(Alpha)
                   - (Beta - 1.0) * DigammaFunction.Calculate(Beta)
                   + (sum - 2.0) * DigammaFunction.Calculate(sum);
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

        if (x < 0.0 || x > 1.0)
            return double.NegativeInfinity;

        if (x == 0.0)
            return LogBoundaryDensity(Alpha, Beta);

        if (x == 1.0)
            return LogBoundaryDensity(Beta, Alpha);

        if (IsUniform)
            return 0.0;

        return (Alpha - 1.0) * Math.Log(x)
               + (Beta - 1.0) * double.LogP1(-x)
               - _logBeta;
    }

    public double CumulativeDistribution(double x)
    {
        if (double.IsNaN(x))
            return double.NaN;

        if (x <= 0.0)
            return 0.0;

        if (x >= 1.0)
            return 1.0;

        if (IsUniform)
            return x;

        return EvaluateCdf(x, Alpha, Beta);
    }

    public double LogCumulativeDistribution(double x)
    {
        if (double.IsNaN(x))
            return double.NaN;

        if (x <= 0.0)
            return double.NegativeInfinity;

        if (x >= 1.0)
            return 0.0;

        var cumulative = CumulativeDistribution(x);

        return cumulative <= 0.5
            ? Math.Log(cumulative)
            : double.LogP1(-SurvivalFunction(x));
    }

    public double Quantile(double p)
    {
        MathArgumentException.ThrowIfNotFinite(p);
        MathArgumentException.ThrowIfNotInRange(p, Interval.Closed(0.0, 1.0));

        if (p == 0.0 || p == 1.0 || IsUniform)
            return p;

        if (IsSymmetric && p == 0.5)
            return 0.5;

        return p <= 0.5
            ? InverseCdf(p, Alpha, Beta)
            : 1.0 - InverseCdf(1.0 - p, Beta, Alpha);
    }

    #endregion

    #region Reliability

    public double SurvivalFunction(double x)
    {
        switch (x)
        {
            case Double.NaN: return double.NaN;
            case <= 0.0: return 1.0;
            case >= 1.0: return 0.0;
        }

        if (IsUniform)
            return 1.0 - x;

        return EvaluateCdf(1.0 - x, Beta, Alpha);
    }

    public double LogSurvivalFunction(double x)
    {
        if (double.IsNaN(x))
            return double.NaN;

        if (x <= 0.0)
            return 0.0;

        if (x >= 1.0)
            return double.NegativeInfinity;

        var survival = SurvivalFunction(x);

        return survival <= 0.5
            ? Math.Log(survival)
            : double.LogP1(-CumulativeDistribution(x));
    }

    public double HazardFunction(double x)
    {
        return Math.Exp(LogHazardFunction(x));
    }

    public double LogHazardFunction(double x)
    {
        if (double.IsNaN(x) || x > 1.0)
            return double.NaN;

        if (x < 0.0)
            return double.NegativeInfinity;

        if (x == 1.0)
            return double.PositiveInfinity;

        return LogProbabilityDensity(x)
               - LogSurvivalFunction(x);
    }

    public double CumulativeHazardFunction(double x)
    {
        return -LogSurvivalFunction(x);
    }

    #endregion

    #region Moments

    private UnivariateMoments<double> CalculateMoments()
    {
        var p = _mean;
        var q = _complementaryMean;
        var f = _inverseConcentration;

        var pq = p * q;
        var difference = p - q;
        var variance = pq * f;
        var skewness = 2.0 * (q - p) * Math.Sqrt(f) / ((1.0 + f) * Math.Sqrt(p) * Math.Sqrt(q));
        var excessKurtosis = 6.0 * f * (difference * difference - pq * (1.0 + f)) / (pq * (1.0 + f) * (1.0 + 2.0 * f));

        return new(p, variance, skewness, excessKurtosis);
    }

    public double RawMoment(int order)
    {
        MathArgumentException.ThrowIfNegative(order);

        var result = 1.0;

        for (var i = 0; i < order; i++) 
            result *= ShapeRatio(Alpha + i, Beta);

        return result;
    }

    public double CentralMoment(int order)
    {
        MathArgumentException.ThrowIfNegative(order);

        return order switch
        {
            0 => 1.0,
            1 => 0.0,
            2 => Moments.Variance,
            _ => StandardizedMoment(order) * IntegerPower.Calculate(StandardDeviation, order)
        };
    }

    public double StandardizedMoment(int order)
    {
        MathArgumentException.ThrowIfNegative(order);

        switch (order)
        {
            case 0: return 1.0;
            case 1: return 0.0;
            case 2: return 1.0;
            case 3: return Moments.Skewness;
            case 4: return Moments.Kurtosis;
        }

        if (IsSymmetric && (order & 1) != 0)
            return 0.0;

        var previous = Moments.Skewness;
        var current = Moments.Kurtosis;

        var f = _inverseConcentration;
        var asymmetry = (_complementaryMean - _mean) / StandardDeviation;

        for (long n = 5; n <= order; n++)
        {
            var k = n - 1.0;
            var denominator = 1.0 + (n - 2.0) * f;

            var next = (k * previous + k * f * asymmetry * current) / denominator;

            previous = current;
            current = next;
        }

        return current;
    }

    #endregion

    #region Numerical Functions

    private static double EvaluateCdf(double x, double alpha, double beta)
    {
        var result = RegularizedIncompleteBetaFunction.Calculate(x, alpha, beta);

        if (!double.IsFinite(result))
            throw new ArithmeticException("Failed to evaluate the Beta CDF.");

        return Math.Clamp(result, 0.0, 1.0);
    }

    private static double InverseCdf(double probability, double alpha, double beta)
    {
        var low = 0.0;
        var high = 1.0;

        for (var i = 0; i < QuantileIterations; i++)
        {
            var middle = low + (high - low) * 0.5;

            if (middle == low || middle == high)
                break;

            var cumulative =
                EvaluateCdf(middle, alpha, beta);

            if (cumulative < probability)
                low = middle;
            else
                high = middle;
        }

        return high;
    }

    private static double LogBoundaryDensity(double shape, double oppositeShape)
    {
        return shape switch
        {
            < 1.0 => double.PositiveInfinity,
            > 1.0 => double.NegativeInfinity,
            _ => Math.Log(oppositeShape)
        };
    }

    private static double ShapeRatio(double alpha, double beta)
    {
        if (alpha >= beta)
            return 1.0 / (1.0 + beta / alpha);

        var ratio = alpha / beta;

        return ratio / (1.0 + ratio);
    }

    private static double CalculateInverseConcentration(double alpha, double beta)
    {
        var maximum = Math.Max(1.0, Math.Max(alpha, beta));
        var inverse = 1.0 / maximum;

        return inverse / (alpha / maximum + beta / maximum + inverse);
    }

    #endregion
}