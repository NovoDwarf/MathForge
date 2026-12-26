using System.Numerics;
using MathForge.Numerics.Scalars;
using Xunit;

namespace MathForge.Tests.Mathematics.Numerics.Scalars;

public sealed class DecimalParts_Decomposition_Tests
{
    [Fact]
    public void Decompose_PreservesAllCoefficientBitsAndStoredScale()
    {
        var maximum = (BigInteger.One << 96) - 1;
        decimal value = new(-1, -1, -1, true, 28);

        var result = DecimalParts.Decompose(value);

        Assert.Equal((-maximum, 28), result);
        Assert.Equal((maximum, 0), DecimalParts.Decompose(decimal.MaxValue));
        Assert.Equal((-maximum, 0), DecimalParts.Decompose(decimal.MinValue));
    }

    [Fact]
    public void Decompose_PreservesTrailingZerosAndZeroScale()
    {
        decimal value = new(123400, 0, 0, true, 4);
        decimal zero = new(0, 0, 0, true, 7);

        var result = DecimalParts.Decompose(value);
        var zeroResult = DecimalParts.Decompose(zero);

        Assert.Equal((new BigInteger(-123400), 4), result);
        Assert.Equal((BigInteger.Zero, 7), zeroResult);
    }
}
