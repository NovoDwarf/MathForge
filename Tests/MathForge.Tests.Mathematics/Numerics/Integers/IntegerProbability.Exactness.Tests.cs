using System.Numerics;
using MathForge.Numerics.Integers;
using Xunit;

namespace MathForge.Tests.Mathematics.Numerics.Integers;

public sealed class IntegerProbability_Exactness_Tests
{
    [Fact]
    public void IntegerProbability_UsesExactProducts_WhenProbabilityIsSubnormalOrAtBoundary()
    {
        var scale = BigInteger.One << 1074;
        var odd = scale + BigInteger.One;

        var exact = IntegerProbability.CeilingProduct(scale, double.Epsilon);
        var rounded = IntegerProbability.CeilingProduct(odd, double.Epsilon);
        var zero = IntegerProbability.CeilingProduct(scale, 0d);
        var one = IntegerProbability.CeilingProduct(scale, 1d);

        Assert.Equal(BigInteger.One, exact);
        Assert.Equal(new BigInteger(2), rounded);
        Assert.Equal(BigInteger.Zero, zero);
        Assert.Equal(scale, one);
    }
}
