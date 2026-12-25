using Xunit;

namespace MathForge.Tests.Random.Generators.ChaCha;

public class ChaCha_References_Tests
{
    [Fact]
    public void ChaCha20_ShouldMatchReferenceVectorRfc8439_WhenSeeded()
    {
        uint[] key =
        [
            0x03020100, 0x07060504,
            0x0B0A0908, 0x0F0E0D0C,
            0x13121110, 0x17161514,
            0x1B1A1918, 0x1F1E1D1C
        ];

        uint[] nonce =
        [
            0x09000000,
            0x4A000000,
            0x00000000
        ];

        uint[] expected =
        [
            0xE4E7F110, 0x15593BD1,
            0x1FDD0F50, 0xC47120A3,
            0xC7F4D1C7, 0x0368C033,
            0x9AAA2204, 0x4E6CD4C3,
            0x466482D2, 0x09AA9F07,
            0x05D7C214, 0xA2028BD9,
            0xD19C12B5, 0xB94E16DE,
            0xE883D0CB, 0x4E3C50A2
        ];

        var random = new MathForge.Random.Generators.ChaCha(
            key,
            nonce,
            rounds: 20,
            counter: 1);
        var actual = new uint[expected.Length];

        for (var index = 0; index < actual.Length; index++)
            actual[index] = random.NextUInt32();

        Assert.Equal(expected, actual);
    }
}
