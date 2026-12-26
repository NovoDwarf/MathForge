using System.Runtime.CompilerServices;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Random.Seeding;

namespace MathForge.Random.Generators.Philox;

/// <summary>
/// A Philox2x64 counter-based pseudo-random number generator with a 128-bit counter and a 64-bit key.
/// </summary>
/// <remarks>
/// Based on the Random123 algorithm described in <see href="https://random123.com/papers/random123sc11.pdf"> Parallel Random Numbers: As Easy as 1, 2, 3</see>.
/// Uses wide integer multiplication, XOR operations and Weyl sequence key increments.
/// This implementation uses 10 rounds by default.
/// This generator is not intended for cryptographic applications.
/// </remarks>
/// <seealso href="https://bashtage.github.io/randomgen/bit_generators/philox.html"/>
public sealed class Philox2x64 : Random64, ICounterBasedRandom<UInt128>
{
    [InlineArray(ValuesPerBlock)]
    private struct BlockBuffer
    {
        private ulong _element0;
    }

    private const int ValuesPerBlock = 2;
    private const int DefaultRounds = 10;

    private const ulong Multiplier = 0xD2B74407B1CE6E93UL;
    private const ulong WeylIncrement = 0x9E3779B97F4A7C15UL;

    private readonly int _rounds;
    private readonly ulong _key;
    
    /// <summary>Initializes Philox2x64 with a seed obtained from the system random source.</summary>
    public Philox2x64() : this(RandomSeed.Create64()) { }

    /// <summary>Initializes Philox2x64 from explicit key material and the supplied stream parameters.</summary>
    /// <param name="key">Key material used to initialize the generator.</param>
    /// <param name="counter">Initial block counter.</param>
    /// <param name="rounds">Number of rounds used to generate a block.</param>
    public Philox2x64(ulong key, UInt128 counter = default, int rounds = DefaultRounds)
    {
        MathGuard.ThrowIfNegativeOrZero(rounds);

        _key = key;
        _counter = counter;
        _rounds = rounds;
    }
    
    private BlockBuffer _buffer;
    private UInt128 _counter;
    private int _bufferOffset = ValuesPerBlock;
    
    /// <summary>Returns the next unsigned 64-bit value.</summary>
    public override ulong NextUInt64()
    {
        if (_bufferOffset < ValuesPerBlock)
            return _buffer[_bufferOffset++];

        GenerateBlock();

        _counter = unchecked(_counter + 1);
        _bufferOffset = 0;

        return _buffer[_bufferOffset++];
    }

    /// <summary>Gets the number of native output values produced by one counter block.</summary>
    public int BlockSize => ValuesPerBlock;

    /// <summary>Skips the specified number of native output values without returning them.</summary>
    /// <param name="steps">Number of native outputs to skip.</param>
    public void Advance(UInt128 steps)
    {
        if (!CounterAdvance.Advance(ref _counter, ref _bufferOffset, ValuesPerBlock, steps))
            return;

        GenerateBlock();
        unchecked { _counter++; }
    }

    /// <summary>Advances the counter by the supplied number of output blocks.</summary>
    /// <param name="blocks">Number of complete output blocks to skip.</param>
    public void AdvanceBlocks(UInt128 blocks)
    {
        if (!CounterAdvance.AdvanceBlocks(ref _counter, _bufferOffset, ValuesPerBlock, blocks))
            return;

        GenerateBlock();
        unchecked { _counter++; }
    }

    private void GenerateBlock()
    {
        unchecked
        {
            var x0 = (ulong)_counter;
            var x1 = (ulong)(_counter >> 64);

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

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void Round(ref ulong x0, ref ulong x1, ulong key)
    {
        var high = Math.BigMul(x0, Multiplier, out var low);

        x0 = high ^ x1 ^ key;
        x1 = low;
    }
}