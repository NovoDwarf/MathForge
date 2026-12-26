using MathForge.Distributions.Univariate.Continuous.StudentT;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Statistics.Inference;

/// <summary>
/// Two-sided inference for a mean or a difference of means.
/// </summary>
public sealed class TTestResult
{
    internal TTestResult(double estimate, double nullValue, double standardError, double degreesOfFreedom)
    {
        MathGuard.ThrowIfNotFinite(nullValue);
       
        if (!(NumericUtils.GreaterThan(standardError, 0)))
            throw new ArithmeticException("The test requires finite, positive standard error and degrees of freedom.");
       
        MathGuard.ThrowIfNotFinite(standardError);
        MathGuard.ThrowIfNotFinite(degreesOfFreedom);

        Estimate = estimate;
        StandardError = standardError;
        DegreesOfFreedom = degreesOfFreedom;
        Statistic = (estimate - nullValue) / standardError;
    }

    /// <summary>
    /// Estimated mean or mean difference.
    /// </summary>
    public double Estimate { get; }
    
    /// <summary>
    /// Estimated standard error of the estimate.
    /// </summary>
    public double StandardError { get; }
    
    /// <summary>
    /// Degrees of freedom, possibly fractional for Welch's test.
    /// </summary>
    public double DegreesOfFreedom { get; }
   
    /// <summary>
    /// Signed t statistic.
    /// </summary>
    public double Statistic { get; }
   
    /// <summary>
    /// Two-sided tail probability under the null hypothesis.
    /// </summary>
    public double PValue => 2 * StudentTFunctions<double>.SurvivalFunction(DegreesOfFreedom, Math.Abs(Statistic));

    /// <summary>
    /// Central confidence interval for the estimate.
    /// </summary>
    public (double Lower, double Upper) ConfidenceInterval(double confidence = 0.95)
    {
        if (NumericUtils.LessThanOrEqual(confidence, 0d) || NumericUtils.GreaterThanOrEqual(confidence, 1d))
            throw new ArgumentOutOfRangeException(nameof(confidence));

        var margin = -StudentTFunctions<double>.Quantile(DegreesOfFreedom, (1 - confidence) / 2) * StandardError;
        
        return (Estimate - margin, Estimate + margin);
    }
}
