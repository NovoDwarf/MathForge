using MathForge.Numerical.RootFinding;
using Xunit;

namespace MathForge.Tests.Numerical.RootFinding;

public class Bisection_LowerBound_Tests
{
    [Theory]
    [InlineData(-2.0, -1.0, -1.5)]
    [InlineData(-2.0, 3.0, -1.5)]
    [InlineData(-2.0, 3.0, 0.0)]
    [InlineData(-2.0, 3.0, 0.25)]
    [InlineData(0.0, 3.0, 1.5)]
    public void LowerBound_FindsFirstRepresentableValue_WhenUsingDouble(double lower, double upper, double threshold)
    {
        var result = Bisection.LowerBoundRepresentable(Predicate, lower, upper);

        Assert.Equal(threshold, result);
        Assert.True(Predicate(result));
        Assert.False(Predicate(double.BitDecrement(result)));
        
        return;

        bool Predicate(double value) => value >= threshold;
    }

    [Fact]
    public void LowerBound_FindsSubnormal_WhenSearchingEntireFiniteRange()
    {
        var threshold = double.Epsilon;

        var result = Bisection.LowerBoundRepresentable(Predicate, -double.MaxValue, double.MaxValue);

        Assert.Equal(threshold, result);
        Assert.False(Predicate(double.BitDecrement(result)));
       
        return;

        bool Predicate(double value) => value >= threshold;
    }

    [Fact]
    public void LowerBound_HandlesFloatAndHalf_WhenCrossingZero()
    {
        const float floatThreshold = -float.Epsilon;
        var halfThreshold = (Half)0.25;

        var actualFloat = Bisection.LowerBoundRepresentable(FloatPredicate, -float.MaxValue, float.MaxValue);
        var actualHalf = Bisection.LowerBoundRepresentable(HalfPredicate, -Half.MaxValue, Half.MaxValue);

        Assert.Equal(floatThreshold, actualFloat);
        Assert.False(FloatPredicate(float.BitDecrement(actualFloat)));
        Assert.Equal(halfThreshold, actualHalf);
        Assert.False(HalfPredicate(Half.BitDecrement(actualHalf)));
       
        return;

        bool FloatPredicate(float value) => value >= floatThreshold;

        bool HalfPredicate(Half value) => value >= halfThreshold;
    }

    [Fact]
    public void LowerBound_RejectsSearch_WhenPredicateIsUnbracketedOrBoundsAreNonFinite()
    {
        var predicate = (double value) => value >= 0;

        var unbracketed = Record.Exception(() => Bisection.LowerBoundRepresentable(predicate, -2d, -1d));
        var infinite = Record.Exception(() => Bisection.LowerBoundRepresentable(predicate, double.NegativeInfinity, 1d));

        Assert.IsType<ArgumentException>(unbracketed);
        Assert.IsType<ArgumentException>(infinite, exactMatch: false);
    }
}
