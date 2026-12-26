using System.Runtime.CompilerServices;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Random.Seeding;

namespace MathForge.Random.Generators.Philox;

/// <summary>
/// A Philox4x64 counter-based pseudo-random number generator with a 128-bit counter and a 64-bit key.
/// </summary>
/// <remarks>
/// Based on the Random123 algorithm described in <see href="https://random123.com/papers/random123sc11.pdf">Parallel Random Numbers: As Easy as 1, 2, 3</see>.
/// Uses wide integer multiplication, XOR operations and Weyl sequence key increments.
/// This implementation uses 10 rounds by default.
/// The initial key is generated using deterministic seed expansion.
/// This generator is not intended for cryptographic applications.
/// </remarks>
/// <seealso href="https://bashtage.github.io/randomgen/bit_generators/philox.html"/>
public sealed class Philox4x32 : Random32, ICounterBasedRandom<UInt128>
{
    [InlineArray(KeySize)]
    private struct KeyBuffer
    {
        private uint _element0;
    }

    [InlineArray(ValuesPerBlock)]
    private struct BlockBuffer
    {
        private uint _element0;
    }

    private const int ValuesPerBlock = 4;
    private const int KeySize = 2;
    private const int DefaultRounds = 10;

    private const uint Multiplier1 = 0xD2511F53U;
    private const uint Multiplier2 = 0xCD9E8D57U;

    private const uint WeylIncrement1 = 0x9E3779B9U;
    private const uint WeylIncrement2 = 0xBB67AE85U;

    private readonly int _rounds;
    
    /// <summary>Initializes Philox4x32 with a seed obtained from the system random source.</summary>
    public Philox4x32() : this(RandomSeed.Create64()) { }

    /// <summary>Initializes a reproducible Philox4x32 stream from the supplied seed.</summary>
    /// <param name="seed">Seed used to reproduce the initial state.</param>
    /// <param name="counter">Initial block counter.</param>
    /// <param name="rounds">Number of rounds used to generate a block.</param>
    public Philox4x32(ulong seed, UInt128 counter = default, int rounds = DefaultRounds) : this(RandomSeed.Expand32(seed, KeySize), counter, rounds) { }

    /// <summary>Initializes Philox4x32 from explicit key material and the supplied stream parameters.</summary>
    /// <param name="key">Key material used to initialize the generator.</param>
    /// <param name="counter">Initial block counter.</param>
    /// <param name="rounds">Number of rounds used to generate a block.</param>
    public Philox4x32(ReadOnlySpan<uint> key, UInt128 counter = default, int rounds = DefaultRounds)
    {
        MathGuard.ThrowIfNegativeOrZero(rounds);
        MathGuard.ThrowIfNotEquals(key.Length, KeySize, nameof(key));

        key.CopyTo(_key);

        _counter = counter;
        _rounds = rounds;
    }
    
    private KeyBuffer _key;
    private BlockBuffer _buffer;
    private UInt128 _counter;

    private int _bufferOffset = ValuesPerBlock;
    
    /// <summary>Returns the next unsigned 32-bit value.</summary>
    public override uint NextUInt32()
    {
        if (_bufferOffset < ValuesPerBlock)
            return _buffer[_bufferOffset++];

        GenerateBlock();

        _counter++;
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
            var x0 = (uint)_counter;
            var x1 = (uint)(_counter >> 32);
            var x2 = (uint)(_counter >> 64);
            var x3 = (uint)(_counter >> 96);

            var key0 = _key[0];
            var key1 = _key[1];

            for (var index = 0; index < _rounds; index++)
            {
                Round(ref x0, ref x1, ref x2, ref x3, key0, key1);

                key0 += WeylIncrement1;
                key1 += WeylIncrement2;
            }

            _buffer[0] = x0;
            _buffer[1] = x1;
            _buffer[2] = x2;
            _buffer[3] = x3;
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void Round(ref uint x0, ref uint x1, ref uint x2, ref uint x3, uint key0, uint key1)
    {
        unchecked
        {
            var product0 = (ulong)x0 * Multiplier1;
            var product1 = (ulong)x2 * Multiplier2;

            var high0 = (uint)(product0 >> 32);
            var low0 = (uint)product0;

            var high1 = (uint)(product1 >> 32);
            var low1 = (uint)product1;

            x0 = high1 ^ x1 ^ key0;
            x1 = low1;

            x2 = high0 ^ x3 ^ key1;
            x3 = low0;
        }
    }
}