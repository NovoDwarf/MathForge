using System.Numerics;

namespace MathForge.Random.Abstractions;

internal static class CounterAdvance
{
    public static bool Advance<TCounter>(ref TCounter counter, ref int offset, int blockSize, TCounter steps)
        where TCounter : IBinaryInteger<TCounter>
    {
        if (steps == TCounter.Zero)
            return false;

        var remaining = TCounter.CreateChecked(blockSize - offset);
        if (steps <= remaining)
        {
            offset += int.CreateChecked(steps);
            return false;
        }

        steps -= remaining;
        counter = unchecked(counter + (steps >> BitOperations.TrailingZeroCount((uint)blockSize)));
        
        var nextOffset = int.CreateChecked(steps & TCounter.CreateChecked(blockSize - 1));
       
        offset = nextOffset == 0 ? blockSize : nextOffset;
        return nextOffset != 0;
    }

    public static bool AdvanceBlocks<TCounter>(ref TCounter counter, int offset, int blockSize, TCounter blocks)
        where TCounter : IBinaryInteger<TCounter>
    {
        if (blocks == TCounter.Zero)
            return false;

        if (offset == blockSize)
        {
            counter = unchecked(counter + blocks);
            return false;
        }

        counter = unchecked(counter + blocks - TCounter.One);
        return true;
    }
}
