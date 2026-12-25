using MathForge.Random.Generators.Philox;
using Xunit;

namespace MathForge.Tests.Random.Generators.Philox;

public sealed class Philox4x32_Validation_Tests
{
    [Fact]
    public void Constructor_ThrowsArgumentOutOfRangeException_WhenKeyIsEmpty()
    {
        uint[] key = [];

        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => _ = new Philox4x32(key));

        Assert.Equal(nameof(key), exception.ParamName);
        Assert.Equal(0, exception.ActualValue);
    }
}
