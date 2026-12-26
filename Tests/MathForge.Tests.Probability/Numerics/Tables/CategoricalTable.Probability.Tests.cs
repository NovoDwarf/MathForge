using MathForge.Numerics.Tables;

namespace MathForge.Tests.Probability.Numerics.Tables;

public sealed class CategoricalTable_Probability_Tests
{
    [Fact]
    public void GetModes_OnlyIncludesExactTiesAtTheMaximum()
    {
        var table = new CategoricalTable<double>([1, 1, 2, 2 - 1e-13, 2]);
        Assert.Equal(new[] { 2, 4 }, table.GetModes());
    }

    [Fact]
    public void Normalize_PreservesZeroProbabilityCategories_WhenRescalingWeights()
    {
        var weights = new double[] { 0, 1, 0, 3, 0 };
        var table = new CategoricalTable<double>(weights);

        var masses = Enumerable.Range(0, weights.Length).Select(table.ProbabilityMass).ToArray();
        var cumulative = Enumerable.Range(0, weights.Length).Select(table.CumulativeDistribution).ToArray();
        var lower = table.Quantile(0d);
        var upper = table.Quantile(1d);

        Assert.Equal(new[] { 0, 0.25, 0, 0.75, 0 }, masses);
        Assert.Equal(new[] { 0, 0.25, 0.25, 1, 1 }, cumulative);
        Assert.Equal(1, lower);
        Assert.Equal(3, upper);
        Assert.Equal(2, table.ActiveCategoryCount);
    }
}
