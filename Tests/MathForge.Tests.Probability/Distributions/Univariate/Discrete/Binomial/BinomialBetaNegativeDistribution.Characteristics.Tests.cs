using MathForge.Distributions.Univariate.Discrete.Binomial;

namespace MathForge.Tests.Probability.Distributions.Univariate.Discrete.Binomial;

public sealed class BinomialBetaNegativeDistribution_Characteristics_Tests
{
    [Fact]
    public void Characteristics_MatchKnownMomentsAndSupport()
    {
        var law = new BinomialBetaNegativeDistribution<long, float>(2f, 5f, 3f);

        var factorial = law.FactorialMoment(2);

        Assert.Equal(0L, law.Minimum);
        Assert.Equal(1.5f, law.Mean);
        Assert.Equal(5.25f, law.Variance);
        Assert.Equal(6f, factorial);
        Assert.Equal(float.PositiveInfinity, law.FactorialMoment(5));
        Assert.False(law.Contains(-1));
    }
}
