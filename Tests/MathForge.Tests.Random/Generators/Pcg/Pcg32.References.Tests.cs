using MathForge.Random.Generators.Pcg;
using Xunit;

namespace MathForge.Tests.Random.Generators.Pcg;

public class Pcg32_References_Tests
{
    [Fact]
    public void Pcg32_ShouldMatchReferenceVector_WhenSeeded()
    {
        var random = new Pcg32(42, 54);
        uint[] expected = [0xA15C02B7U, 0x7B47F409U, 0xBA1D3330U, 0x83D2F293U, 0xBFA4784BU, 0xCBED606EU];
        var actual = new uint[expected.Length];

        for (var index = 0; index < actual.Length; index++)
            actual[index] = random.NextUInt32();

        Assert.Equal(expected, actual);
    }
}
