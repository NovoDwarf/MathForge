using System.Numerics;
using MathForge.Numerics;
using Xunit;

namespace MathForge.Tests.Mathematics.Numerics;

public sealed class UInt256_Arithmetic_Tests
{
    [Fact]
    public void Multiply_MatchesBigInteger_WhenAllLimbsParticipate()
    {
        var random = new System.Random(19871);
        var mask = (BigInteger.One << 256) - 1;
        Span<byte> bytes = stackalloc byte[32];

        for (var index = 0; index < 2048; index++)
        {
            random.NextBytes(bytes);
            var expectedLeft = new BigInteger(bytes, true);
            random.NextBytes(bytes);
           
            var expectedRight = new BigInteger(bytes, true);
            var left = (UInt256)expectedLeft;
            var right = (UInt256)expectedRight;

                var product = left * right;

                Assert.Equal((expectedLeft * expectedRight) & mask, product);
        }
    }

    [Fact]
    public void UInt256_HandlesBoundaryValues_WhenMultiplyingAndDividing()
    {
        var max = UInt256.MaxValue;
        var small = new UInt256(129);
        var divisor = new UInt256(17);

        var square = max * max;
        var (smallQuotient, smallRemainder) = UInt256.DivRem(small, divisor);
        var (quotient, remainder) = UInt256.DivRem(small, max);

        Assert.Equal(UInt256.One, square);
        Assert.Equal(new UInt256(7), smallQuotient);
        Assert.Equal(new UInt256(10), smallRemainder);
        Assert.Equal(UInt256.Zero, quotient);
        Assert.Equal(small, remainder);
    }

    [Fact]
    public void UInt256_MatchesBigInteger_WhenCheckedOperationsCrossLimbBoundaries()
    {
        var max = (BigInteger.One << 256) - 1;
        var values = new List<BigInteger> { BigInteger.Zero, BigInteger.One, max };
        foreach (var bit in new[] { 64, 128, 192, 255 })
        {
            var power = BigInteger.One << bit;
            values.Add(power - 1);
            values.Add(power);
            values.Add(power + 1);
        }

        foreach (var leftValue in values)
        foreach (var rightValue in values)
        {
            var left = (UInt256)leftValue;
            var right = (UInt256)rightValue;
            var expected = leftValue * rightValue;

            var product = left * right;
            var checkedError = Record.Exception(() => checked(left * right));
           
            (UInt256 Quotient, UInt256 Remainder) division = default;
           
            var divisionError = Record.Exception(() => division = UInt256.DivRem(left, right));

                Assert.Equal(expected & max, product);
            if (expected > max)
                Assert.IsType<OverflowException>(checkedError);
            else
                Assert.Null(checkedError);

            if (rightValue.IsZero)
            {
                Assert.IsType<DivideByZeroException>(divisionError);
                continue;
            }

            Assert.Null(divisionError);
            Assert.Equal(leftValue / rightValue, division.Quotient);
            Assert.Equal(leftValue % rightValue, division.Remainder);
        }
    }
}
