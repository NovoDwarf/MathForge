using MathForge.Numerics.Exceptions;
using MathForge.Statistics.Streaming;

namespace MathForge.Statistics.Regression;

/// <summary>Simple regression with an intercept and residual diagnostics.</summary>
public sealed record LinearRegression(
    double Slope,
    double Intercept,
    double RSquared,
    double ResidualStandardError,
    double SlopeStandardError,
    double InterceptStandardError)
{
    /// <summary>
    /// Fits at least three finite pairs with nonconstant predictors.
    /// </summary>
    public static LinearRegression Fit(ReadOnlySpan<double> x, ReadOnlySpan<double> y)
    {
        MathGuard.ThrowIfLengthMismatch(x, y.Length, message: "At least three matched pairs are required.");
        MathGuard.ThrowIfLessThan(x.Length, 3, nameof(x), message: "At least three matched pairs are required.");

        var pairs = new RunningCovariance<double>();
        
        for (var i = 0; i < x.Length; i++)
            pairs.Add(x[i], y[i]);

        var slope = pairs.Slope;

        MathGuard.ThrowIfNotFinite(slope, message: "A finite slope requires varying predictors.");

        var intercept = pairs.Intercept;
        var rss = 0.0;
       
        for (var i = 0; i < x.Length; i++)
        {
            var residual = y[i] - Math.FusedMultiplyAdd(slope, x[i], intercept);
            rss += residual * residual;
        }

        var error = Math.Sqrt(rss / (x.Length - 2));
        var slopeError = error / Math.Sqrt(pairs.PredictorVariance * x.Length);
        var interceptError = double.Hypot(error / Math.Sqrt(x.Length), pairs.PredictorMean * slopeError);
        var correlation = pairs.Correlation;
        
        return new LinearRegression(slope, intercept, correlation * correlation, error, slopeError, interceptError);
    }
}
