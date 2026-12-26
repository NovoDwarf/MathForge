using MathForge.Random.Generators.Philox;
using Xunit;

namespace MathForge.Tests.Random.Generators.Philox;

public class Philox4x32_References_Tests
{
    [Fact]
    public void Philox4x32_ShouldMatchReferenceVector_WhenSeeded()
    {
        var random = new Philox4x32([0, 0]);
        uint[] expected = [0x6627E8D5U, 0xE169C58DU, 0xBC57AC4CU, 0x9B00DBD8U];
        var actual = new uint[expected.Length];

        for (var index = 0; index < actual.Length; index++)
            actual[index] = random.NextUInt32();

        Assert.Equal(expected, actual);
    }
}
