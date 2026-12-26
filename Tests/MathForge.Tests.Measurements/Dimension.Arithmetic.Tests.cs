using MathForge.Measurements.Dimensions;

namespace MathForge.Tests.Measurements;

public sealed class Dimension_Arithmetic_Tests
{
    [Fact]
    public void Dimension_PreservesEqualityAndHash_WhenOrderOrZeroExponentsDiffer()
    {
        var input = new Dictionary<string, int> { ["L"] = 1, ["T"] = -1, ["M"] = 0 };
        var first = new Dimension(input);
        var second = new Dimension(new Dictionary<string, int> { ["T"] = -1, ["L"] = 1 });
        input["L"] = 4;

        Assert.True(first == second);
        Assert.False(first != second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
        Assert.NotNull(first);
        Assert.Equal(1, first.Exponents["L"]);
    }

    [Fact]
    public void Dimension_CombinesAndCancelsExponents_WhenApplyingOperations()
    {
        var length = new Dimension(new Dictionary<string, int> { ["L"] = 1 });
        var time = new Dimension(new Dictionary<string, int> { ["T"] = 1 });
        var velocity = length / time;

        Assert.Equal(length, velocity * time);
        Assert.Equal(Dimension.Dimensionless, length.Pow(0));
        Assert.Equal(length.Invert(), length.Pow(-1));
        Assert.Equal(2, length.Pow(2).Exponents["L"]);
        Assert.True((length / length).IsDimensionless);
    }

    [Fact]
    public void Dimension_ChecksOverflow_WhenExponentsDoNotCancel()
    {
        var min = new Dimension(new Dictionary<string, int> { ["L"] = int.MinValue });
        var max = new Dimension(new Dictionary<string, int> { ["L"] = int.MaxValue });
        var one = new Dimension(new Dictionary<string, int> { ["L"] = 1 });

        Assert.Equal(Dimension.Dimensionless, min / min);
        Assert.Throws<OverflowException>(() => min.Invert());
        Assert.Throws<OverflowException>(() => min.Pow(-1));
        Assert.Throws<OverflowException>(() => max * one);
        Assert.Throws<OverflowException>(() => min / one);
    }
}
