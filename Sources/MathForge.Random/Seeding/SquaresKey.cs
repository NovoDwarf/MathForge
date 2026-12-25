using MathForge.Numerics.Exceptions;
using MathForge.Random.Generators.SplitMix;

namespace MathForge.Random.Seeding;

internal static class SquaresKey
{
    private const int NibbleSize = 4;
    private const int NibbleCount = 16;
    private const int UniqueNibbleCount = 8;
    private const int NibbleMask = 0xF;

    public static ulong Create(ulong seed)
    {
        var random = new SplitMix64(seed);

        ulong key = 0;
        uint used = 0;

        for (var index = 0; index < NibbleCount; index++)
        {
            uint nibble;

            do
            {
                nibble = random.NextUInt32() & NibbleMask;
            }
            while (
                nibble == 0 ||
                (index == 0 && (nibble & 1) == 0) ||
                (index < UniqueNibbleCount && (used & (1U << (int)nibble)) != 0) ||
                (index >= UniqueNibbleCount && nibble == ((key >> ((index - UniqueNibbleCount) * NibbleSize)) & NibbleMask))
            );

            used |= 1U << (int)nibble;
            key |= (ulong)nibble << (index * NibbleSize);
        }

        return key;
    }

    public static void Validate(ulong key)
    {
        MathGuard.ThrowIfEven(key, message: "Squares key must be odd.");
        
        uint used = 0;

        for (var index = 0; index < NibbleCount; index++)
        {
            var nibble = (uint)((key >> (index * NibbleSize)) & NibbleMask);

            MathGuard.ThrowIfZero(nibble, message: "Squares key must not contain zero nibbles.");
            
            if (index < UniqueNibbleCount)
            {
                var mask = 1U << (int)nibble;

                if ((used & mask) != 0)
                    throw new ArgumentException("The lower eight nibbles must be unique.", nameof(key));

                used |= mask;
            }
            else
            {
                var lowerNibble = (uint)((key >> ((index - UniqueNibbleCount) * NibbleSize)) & NibbleMask);

                MathGuard.ThrowIfEquals(nibble, lowerNibble, nameof(key), "Corresponding nibbles must differ.");
            }
        }
    }
}