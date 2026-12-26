using MathForge.Distributions.Univariate.Discrete.FlorySchulz;

namespace MathForge.Tests.Probability.Distributions.Univariate.Discrete.FlorySchulz;

public sealed class FlorySchulzDistribution_Characteristics_Tests
{
    [Fact]
    public void Characteristics_MatchKnownMomentsAndSupport()
    {
        var law = new FlorySchulzDistribution<long, float>(0.5f);

        var survival = law.SurvivalFunction(2);

        Assert.Equal(1L, law.Minimum);
        Assert.Equal(new long[] { 1, 2 }, law.Modes);
        Assert.Equal(3f, law.Mean);
        Assert.Equal(4f, law.Variance);
        Assert.Equal(0.5d, survival, 1e-5);
        Assert.Equal(1d, law.ProbabilityGeneratingFunction(1f), 1e-6);
        Assert.False(new FlorySchulzDistribution<long, float>(1f).Contains(2));
    }
}
