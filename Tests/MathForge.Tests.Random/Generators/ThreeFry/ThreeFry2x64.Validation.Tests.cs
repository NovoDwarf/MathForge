using MathForge.Random.Generators.ThreeFry;
using Xunit;

namespace MathForge.Tests.Random.Generators.ThreeFry;

public sealed class ThreeFry2x64_Validation_Tests
{
    [Fact]
    public void Constructor_ThrowsArgumentOutOfRangeException_WhenKeyIsEmpty()
    {
        ulong[] key = [];

        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => _ = new ThreeFry2x64(key));

        // Assert
        Assert.Equal(nameof(key), exception.ParamName);
        Assert.Equal(0, exception.ActualValue);
    }
}
