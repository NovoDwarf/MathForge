using MathForge.Random.Generators.SplitMix;
using MathForge.Statistics.Inference;
using MathForge.Statistics.Regression;
using MathForge.Statistics.Resampling;
using Xunit;

namespace MathForge.Tests.Statistics;

public sealed class InferenceTests
{
    [Fact]
    public void CauchyCaseHasKnownTailsAndInterval()
    {
        var test = TTest.OneSample([0, 2]);
       
        Assert.Equal(1, test.Statistic);
        Assert.Equal(0.5, test.PValue, 12);
       
        var interval = test.ConfidenceInterval(0.5);
        
        Assert.Equal(0, interval.Lower, 12);
        Assert.Equal(2, interval.Upper, 12);
        Assert.Equal(1, TTest.Paired([4, 6], [4, 4]).Statistic);
        Assert.Throws<ArithmeticException>(() => TTest.OneSample([1, 1]));
    }

    [Fact]
    public void WelchUsesFractionalDegreesOfFreedom()
    {
        var result = TTest.Welch([0, 2], [0, 4]);
        Assert.Equal(25.0 / 17, result.DegreesOfFreedom, 12);
        Assert.Equal(-1 / Math.Sqrt(5), result.Statistic, 12);
    }

    [Fact]
    public void BootstrapReplaysSeededSamples()
    {
        static (double, double) Draw() => Bootstrap.PercentileInterval([1, 2, 4],
            x => (x[0] + x[1] + x[2]) / 3, new SplitMix64(17), 100);

        var interval = Draw();
        Assert.Equal(interval, Draw());
        Assert.True(interval.Item1 < interval.Item2);
    }

    [Fact]
    public void RegressionUsesTwoFittedParameters()
    {
        var fit = LinearRegression.Fit([-1, 0, 1], [1, 0, 3]);
        Assert.Equal(1, fit.Slope, 12);
        Assert.Equal(3.0 / 7, fit.RSquared, 12);
        Assert.Equal(Math.Sqrt(8.0 / 3), fit.ResidualStandardError, 12);
        Assert.Equal(Math.Sqrt(4.0 / 3), fit.SlopeStandardError, 12);
    }
}
