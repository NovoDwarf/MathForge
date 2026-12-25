using MathForge.Numerics.Logarithmic;
using Xunit;

namespace MathForge.Tests.Mathematics.Numerics.Logarithmic;

public sealed class SignedLog_Representation_Tests
{
    [Fact]
    public void SignedLog_RepresentsCanonicalZero_WhenDefaultConstructed()
    {
        var zero = SignedLog<double>.Zero;
        var constructed = new SignedLog<double>(0d, 15d);

        var value = default(SignedLog<double>);
        var added = value + SignedLog<double>.One;

        Assert.True(value.IsZero);
        Assert.True(double.IsNegativeInfinity(value.LogMagnitude));
        Assert.Equal(0d, value.ToValue());
        Assert.Equal(zero, value);
        Assert.Equal(zero, constructed);
        Assert.Equal(zero.GetHashCode(), value.GetHashCode());
        Assert.Equal(SignedLog<double>.One, added);
    }

    [Fact]
    public void SignedLog_RetainsNonzeroMagnitude_WhenTermsAlmostCancel()
    {
        var left = new SignedLog<double>(1d, 0d);
        var right = new SignedLog<double>(-1d, -1e-20);

        var sum = left + right;

        Assert.Equal(1d, sum.Sign);
        Assert.Equal(Math.Log(1e-20), sum.LogMagnitude, 13);
        Assert.InRange(sum.ToValue() / 1e-20, 1d - 1e-14, 1d + 1e-14);
    }
}
