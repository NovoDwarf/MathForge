using MathForge.Distributions.Univariate.Continuous.Normal;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.Normal;

public sealed class NormalDistribution_Validation_Tests
{
    [Fact]
    public void Constructor_ThrowsArgumentException_WhenParametersAreInvalid()
    {
        var exception = Record.Exception((Action)Construct);

        Assert.IsType<ArgumentException>(exception, exactMatch: false);
        
        return;

        void Construct() => _ = new NormalDistribution<double>(0d, 0d);
    }

    [Theory]
    [InlineData(-0.1)]
    [InlineData(1.1)]
    [InlineData(double.NaN)]
    public void Quantile_ThrowsArgumentException_WhenProbabilityIsInvalid(double probability)
    {
        var distribution = new NormalDistribution<double>(0d, 1d);

        var exception = Record.Exception(() => distribution.Quantile(probability));

        Assert.IsType<ArgumentException>(exception, exactMatch: false);
    }
}
