using MathForge.Distributions.Univariate.Continuous.Gamma;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.Gamma;

public sealed class GammaDistribution_Validation_Tests
{
    [Fact]
    public void Constructor_ThrowsArgumentException_WhenParametersAreInvalid()
    {
        var exception = Record.Exception((Action)Construct);

        Assert.IsType<ArgumentException>(exception, exactMatch: false);
        
        return;

        void Construct() => _ = new GammaDistribution<double>(0d, 1d);
    }

    [Theory]
    [InlineData(-0.1)]
    [InlineData(1.1)]
    [InlineData(double.NaN)]
    public void Quantile_ThrowsArgumentException_WhenProbabilityIsInvalid(double probability)
    {
        var distribution = new GammaDistribution<double>(1d, 1d);

        var exception = Record.Exception(() => distribution.Quantile(probability));

        Assert.IsType<ArgumentException>(exception, exactMatch: false);
    }
}
