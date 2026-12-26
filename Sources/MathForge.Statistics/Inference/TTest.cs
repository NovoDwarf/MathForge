using MathForge.Numerics.Exceptions;
using MathForge.Statistics.Streaming;

namespace MathForge.Statistics.Inference;

/// <summary>
/// Two-sided tests of means using sample variance.
/// </summary>
public static class TTest
{
    /// <summary>
    /// Tests the sample mean against a reference value.
    /// </summary>
    public static TTestResult OneSample(ReadOnlySpan<double> sample, double nullValue = 0)
        => Test(Moments(sample), nullValue);

    /// <summary>
    /// Tests the mean of matched differences x minus y.
    /// </summary>
    public static TTestResult Paired(ReadOnlySpan<double> x, ReadOnlySpan<double> y, double nullValue = 0)
    {
        MathGuard.ThrowIfLengthMismatch(x, y.Length, nameof(y));
        MathGuard.ThrowIfLessThan(x.Length, 2, nameof(x));

        var moments = new RunningStatistics<double>();
       
        for (var i = 0; i < x.Length; i++)
            moments.Add(x[i] - y[i]);

        return Test(moments, nullValue);
    }

    /// <summary>
    /// Tests independent means x minus y without assuming equal variances.
    /// </summary>
    public static TTestResult Welch(ReadOnlySpan<double> x, ReadOnlySpan<double> y, double nullValue = 0)
    {
        var first = Moments(x);
        var second = Moments(y);
       
        var a = first.SampleVariance / first.Count;
        var b = second.SampleVariance / second.Count;
       
        var weightX = a / (a + b);
        var weightY = b / (a + b);
        
        var df = 1 / (weightX * weightX / (first.Count - 1) + weightY * weightY / (second.Count - 1));
       
        return new TTestResult(first.Mean - second.Mean, nullValue, Math.Sqrt(a + b), df);
    }

    private static TTestResult Test(RunningStatistics<double> moments, double nullValue)
        => new(moments.Mean, nullValue, Math.Sqrt(moments.SampleVariance / moments.Count), moments.Count - 1);

    private static RunningStatistics<double> Moments(ReadOnlySpan<double> sample)
    {
       MathGuard.ThrowIfLessThan(sample.Length, 2, nameof(sample), "At least two observations are required.");

        var moments = new RunningStatistics<double>();
       
        foreach (var value in sample)
            moments.Add(value);

        return moments;
    }
}
