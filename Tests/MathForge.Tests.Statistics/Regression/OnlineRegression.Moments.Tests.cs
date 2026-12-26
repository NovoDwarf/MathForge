using MathForge.Statistics.Regression;
using Xunit;

namespace MathForge.Tests.Statistics.Regression;

public sealed class OnlineRegression_Moments_Tests
{
    [Fact]
    public void Add_FitsLineWithoutMutatingPriorState()
    {
        OnlineRegression original = default;

        var observed = original.Add(1, 5).Add(2, 8).Add(3, 11);

        Assert.Equal(0L, original.Count);
        Assert.Null(original.Slope);
        Assert.Equal(3L, observed.Count);
        Assert.Equal(3d, observed.Slope!.Value, 13);
        Assert.Equal(1d, observed.RSquared, 13);
    }

    [Fact]
    public void RSquared_DoesNotSquareAnUnscaledCrossMoment()
    {
        var snapshot = new OnlineRegression(50, 0, 0, 1e200, 5e199, 1e200);

        var actual = snapshot.RSquared;

        Assert.Equal(0.25, actual, 14);
    }

    [Fact]
    public void Add_RejectsNonFiniteInputAndUnrepresentableMoments()
    {
        var prior = default(OnlineRegression).Add(double.MaxValue, 1);

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => prior.Add(double.NaN, 0));
        Assert.Throws<ArithmeticException>(() => prior.Add(-double.MaxValue, 0));
        Assert.Equal(1L, prior.Count);
    }
}
