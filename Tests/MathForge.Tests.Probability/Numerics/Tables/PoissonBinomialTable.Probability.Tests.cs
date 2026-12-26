using MathForge.Numerics.Tables;

namespace MathForge.Tests.Probability.Numerics.Tables;

public sealed class PoissonBinomialTable_Probability_Tests
{
    [Fact]
    public void PoissonBinomialTable_ComputesMassAndSurvival_WhenTrialsAreIndependent()
    {
        var table = new PoissonBinomialTable<double>([0.25, 0.5]);

        var mass = table.ProbabilityMass(0);
        var cumulative = table.CumulativeDistribution(1);
        var survival = table.SurvivalFunction(1);
        var quantile = table.Quantile(0.9);

        Assert.Equal(0.375, mass, 1e-12);
        Assert.Equal(0.875, cumulative, 1e-12);
        Assert.Equal(0.125, survival, 1e-12);
        Assert.Equal(2, quantile);
        Assert.Equal(3, table.Count);
    }
}
