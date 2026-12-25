using System.Runtime.CompilerServices;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Random.Seeding;

namespace MathForge.Random.Generators.Philox;

/// <summary>
/// A Philox2x32 counter-based pseudo-random number generator with a 64-bit counter and a 32-bit key.
/// </summary>
/// <remarks>
/// Based on the Random123 algorithm described in <see href="https://random123.com/papers/random123sc11.pdf"> Parallel Random Numbers: As Easy as 1, 2, 3</see>.
/// Uses wide integer multiplication, XOR operations and Weyl sequence key increments.
/// This implementation uses 10 rounds by default.
/// This generator is not intended for cryptographic applications.
/// </remarks>
/// <seealso href="https://bashtage.github.io/randomgen/bit_generators/philox.html"/>
public sealed class Philox2x32 : Random32, ICounterBasedRandom
{
    [InlineArray(ValuesPerBlock)]
    private struct BlockBuffer
    {
        private uint _element0;
    }

    private const int ValuesPerBlock = 2;
    private const int DefaultRounds = 10;

    private const uint Multiplier = 0xD256D193U;
    private const uint WeylIncrement = 0x9E3779B9U;

    private readonly int _rounds;
    private readonly uint _key;
    
    public Philox2x32() : this(RandomSeed.Create32()) { }

    public Philox2x32(uint key, ulong counter = default, int rounds = DefaultRounds)
    {
        MathGuard.ThrowIfNegativeOrZero(rounds);

        _key = key;
        _counter = counter;
        _rounds = rounds;
    }
    
    private BlockBuffer _buffer;
    private ulong _counter;
    private int _bufferOffset = ValuesPerBlock;
    
    public override uint NextUInt32()
    {
        if (_bufferOffset < ValuesPerBlock)
            return _buffer[_bufferOffset++];

        GenerateBlock();

        _counter = unchecked(_counter + 1);
        _bufferOffset = 0;

        return _buffer[_bufferOffset++];
    }

    private void GenerateBlock()
    {
        unchecked
        {
            var x0 = (uint)_counter;
            var x1 = (uint)(_counter >> 32);

            var key = _key;

            for (var index = 0; index < _rounds; index++)
            {
                Round(ref x0, ref x1, key);
                key += WeylIncrement;
            }

            _buffer[0] = x0;
            _buffer[1] = x1;
        }
    }
    
    public int BlockSize => ValuesPerBlock;

    public void Advance(ulong steps)
    {
        if (!CounterAdvance.Advance(ref _counter, ref _bufferOffset, ValuesPerBlock, steps))
            return;

        GenerateBlock();
        unchecked { _counter++; }
    }

    public void AdvanceBlocks(ulong blocks)
    {
        if (!CounterAdvance.AdvanceBlocks(ref _counter, _bufferOffset, ValuesPerBlock, blocks))
            return;

        GenerateBlock();
        unchecked { _counter++; }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void Round(ref uint x0, ref uint x1, uint key)
    {
        unchecked
        {
            var product = (ulong)x0 * Multiplier;

            var high = (uint)(product >> 32);
            var low = (uint)product;

            x0 = high ^ x1 ^ key;
            x1 = low;
        }
    }
}