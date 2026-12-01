using MathForge.Distributions.Univariate.Continuous.Semibounded;
using MathForge.Distributions.Univariate.Continuous.Unbounded;
using MathForge.Distributions.Univariate.Discrete.Finite;
using MathForge.Random.Generators;

namespace MathForge.Tests.Probability;

public sealed class DistributionRegressionTests
{
    [Fact]
    public void GeneratedSet_UpdatesPrivateFieldsThroughTypedAndObjectOverloads()
    {
        var distribution = new UniformDiscreteDistribution();
        distribution.Set(10, 20);
        var typedMinimum = distribution.Minimum;
        var typedMaximum = distribution.Maximum;
        Distribution untyped = distribution;
        untyped.Set(30, 40);

        Assert.Equal(10, typedMinimum);
        Assert.Equal(20, typedMaximum);
        Assert.Equal(30, distribution.Minimum);
        Assert.Equal(40, distribution.Maximum);
    }

    [Fact]
    public void NormalSample_HasExpectedMeanVarianceAndBothSigns()
    {
        var distribution = new NormalDistribution();
        distribution.Set(3.0, 2.0);
        var random = new SplitMix64(12345);
        const int sampleCount = 50000;
        var sum = 0.0;
        var sumSquared = 0.0;
        var belowMean = 0;

        for (var i = 0; i < sampleCount; i++)
        {
            var sample = distribution.Sample(random);
            Assert.True(double.IsFinite(sample));
            sum += sample;
            sumSquared += sample * sample;

            if (sample < 3.0)
            {
                belowMean++;
            }
        }

        var mean = sum / sampleCount;
        var variance = sumSquared / sampleCount - mean * mean;
        Assert.InRange(mean, 2.95, 3.05);
        Assert.InRange(variance, 3.85, 4.15);
        Assert.InRange(belowMean, 24000, 26000);
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(-1.0)]
    public void NormalDistribution_RejectsNonPositiveDeviation(double deviation)
    {
        var distribution = new NormalDistribution();
        Action act = () => distribution.Set(0.0, deviation);

        var exception = Assert.Throws<ArgumentOutOfRangeException>(act);
        Assert.Equal("StandardDeviation", exception.ParamName);
        Assert.Equal(deviation, exception.ActualValue);
    }

    [Fact]
    public void NormalDistribution_RejectsProbabilityOutsideRange()
    {
        var distribution = new NormalDistribution();
        Action act = () => distribution.Quantile(-1);

        var exception = Assert.Throws<ArgumentOutOfRangeException>(act);
        Assert.Equal("p", exception.ParamName);
    }

    [Fact]
    public void ExponentialQuantile_AcceptsInteriorProbability()
    {
        var distribution = new ExponentialDistribution();
        distribution.Set(1.0);

        var result = distribution.Quantile(0.5);

        Assert.Equal(Math.Log(2), result, 12);
    }

    [Fact]
    public void ErlangQuantile_AcceptsInteriorProbability()
    {
        var distribution = new ErlangDistribution();
        distribution.Set(2, 1.0);

        var result = distribution.Quantile(0.5);

        Assert.InRange(distribution.CumulativeDistribution(result), 0.499999999, 0.500000001);
    }

    [Fact]
    public void NormalSample_RejectsNullRandom()
    {
        var distribution = new NormalDistribution();
        Action act = () => distribution.Sample(null!);

        Assert.Throws<ArgumentNullException>(act);
    }
}
