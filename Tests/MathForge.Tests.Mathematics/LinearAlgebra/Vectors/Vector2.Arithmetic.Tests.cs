using System.Numerics;
using MathForge.LinearAlgebra.Vectors;
using MathForge.Numerics;
using Xunit;

namespace MathForge.Tests.Mathematics.LinearAlgebra.Vectors;

public class Vector2_Arithmetic_Tests
{
    [Fact]
    public void Vector_PerformsIntegerArithmeticAndWidensDotProduct_WhenComponentsAreIntegers()
    {
        var left = new Vector2<int>(9, 6);
        var right = new Vector2<int>(3, 2);
        var large = new Vector2<int>(100000, 100000);

        var sum = left + right;
        var quotient = left / right;
        var dot = Vector2<int>.Dot<long>(large, large);

        Assert.Equal(new Vector2<int>(12, 8), sum);
        Assert.Equal(new Vector2<int>(3, 3), quotient);
        Assert.Equal(20_000_000_000L, dot);
        Assert.Equal(new Vector2<int>(18, 12), 2 * left);
    }

    [Fact]
    public void Vector_SupportsArithmetic_WhenUsingDecimalBigIntegerOrUInt256()
    {
        var decimalVector = new Vector2<decimal>(0.1m, 0.2m);
        var big = BigInteger.One << 120;
        var integerVector = new Vector2<BigInteger>(big, big);
        var unsigned = new Vector2<UInt256>(UInt256.One << 128, UInt256.One);

        var decimals = decimalVector * 2m;
        var bigDot = Vector2<BigInteger>.Dot(integerVector, integerVector);
        var unsignedSum = unsigned + Vector2<UInt256>.One;

        Assert.Equal(new Vector2<decimal>(0.2m, 0.4m), decimals);
        Assert.Equal(BigInteger.One << 241, bigDot);
        Assert.Equal(new Vector2<UInt256>((UInt256.One << 128) + UInt256.One, 2U), unsignedSum);
    }

    [Fact]
    public void Tolerance_AvoidsUnderflow_WhenComponentsAreUnsigned()
    {
        var low = new Vector2<uint>(0, 1);
        var high = new Vector2<uint>(uint.MaxValue, 1);

        var close = low.NearlyEquals(high, 1U);

        Assert.False(close);
        Assert.True(low.NearlyEquals(low));
        Assert.Equal(new Vector2<uint>(1, 0), Vector2<uint>.Right);
    }
}
