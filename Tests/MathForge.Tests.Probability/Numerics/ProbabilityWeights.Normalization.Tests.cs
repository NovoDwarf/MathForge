using MathForge.Numerics;

namespace MathForge.Tests.Probability.Numerics;

public sealed class ProbabilityWeights_Normalization_Tests
{
    private static readonly double[] expected = [0.5, 0.5, 0d];

    [Fact]
    public void Normalize_AvoidsOverflow_WhenFiniteWeightsAreLarge()
    {
        var weights = new[] { double.MaxValue, double.MaxValue, 0d };

        var probabilities = ProbabilityWeights.Normalize(weights);

        Assert.Equal(expected, probabilities);
    }

    [Fact]
    public void Normalize_RejectsWeights_WhenAnyWeightIsNegative()
    {
        var weights = new[] { 1d, -1d };

        var exception = Record.Exception(() => ProbabilityWeights.Normalize(weights));

        Assert.IsType<ArgumentException>(exception, exactMatch: false);
    }
}
