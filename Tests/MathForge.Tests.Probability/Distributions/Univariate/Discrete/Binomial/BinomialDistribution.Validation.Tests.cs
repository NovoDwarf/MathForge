using MathForge.Distributions.Univariate.Discrete.Binomial;

namespace MathForge.Tests.Probability.Distributions.Univariate.Discrete.Binomial;

public sealed class BinomialDistribution_Validation_Tests
{
    [Fact]
    public void Constructor_ThrowsArgumentException_WhenParametersAreInvalid()
    {
        var exception = Record.Exception((Action)Construct);

        Assert.IsType<ArgumentException>(exception, exactMatch: false);
       
        return;

        void Construct() => _ = new BinomialDistribution<int, double>(-1, 0.5);
    }

    [Theory]
    [InlineData(-0.1)]
    [InlineData(1.1)]
    [InlineData(double.NaN)]
    public void Quantile_ThrowsArgumentException_WhenProbabilityIsInvalid(double probability)
    {
        var distribution = new BinomialDistribution<int, double>(3, 0.5);

        var exception = Record.Exception(() => distribution.Quantile(probability));

        Assert.IsType<ArgumentException>(exception, exactMatch: false);
    }
}
