using System.Runtime.CompilerServices;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Random.Seeding;

namespace MathForge.Random.Generators.Philox;

/// <summary>
/// A Philox4x64 counter-based pseudo-random number generator with a 256-bit counter and a 128-bit key.
/// </summary>
/// <remarks>
/// Based on the Random123 algorithm described in <see href="https://random123.com/papers/random123sc11.pdf">Parallel Random Numbers: As Easy as 1, 2, 3</see>.
/// Uses wide integer multiplication, XOR operations and Weyl sequence key increments.
/// This implementation uses 10 rounds by default.
/// The initial key is generated using deterministic seed expansion.
/// This generator is not intended for cryptographic applications.
/// </remarks>
/// <seealso href="https://bashtage.github.io/randomgen/bit_generators/philox.html"/>
public sealed class Philox4x64 : Random64, ICounterBasedRandom<UInt256>
{
    [InlineArray(KeySize)]
    private struct KeyBuffer
    {
        private ulong _element0;
    }

    [InlineArray(ValuesPerBlock)]
    private struct BlockBuffer
    {
        private ulong _element0;
    }
    
    private const int ValuesPerBlock = 4;
    private const int KeySize = 2;
    private const int DefaultRounds = 10;

    private const ulong Multiplier1 = 0xD2E7470EE14C6C93UL;
    private const ulong Multiplier2 = 0xCA5A826395121157UL;

    private const ulong WeylIncrement1 = 0x9E3779B97F4A7C15UL;
    private const ulong WeylIncrement2 = 0xBB67AE8584CAA73BUL;

    private readonly int _rounds;
    
    /// <summary>Initializes Philox4x64 with a seed obtained from the system random source.</summary>
    public Philox4x64() : this(RandomSeed.Create64()) { }

    /// <summary>Initializes a reproducible Philox4x64 stream from the supplied seed.</summary>
    /// <param name="seed">Seed used to reproduce the initial state.</param>
    /// <param name="counter">Initial block counter.</param>
    /// <param name="rounds">Number of rounds used to generate a block.</param>
    public Philox4x64(ulong seed, UInt256 counter = default, int rounds = DefaultRounds) : this(RandomSeed.Expand64(seed, KeySize), counter, rounds) { }

    /// <summary>Initializes Philox4x64 from explicit key material and the supplied stream parameters.</summary>
    /// <param name="key">Key material used to initialize the generator.</param>
    /// <param name="counter">Initial block counter.</param>
    /// <param name="rounds">Number of rounds used to generate a block.</param>
    public Philox4x64(ReadOnlySpan<ulong> key, UInt256 counter = default, int rounds = DefaultRounds)
    {
        MathGuard.ThrowIfNegativeOrZero(rounds);
        MathGuard.ThrowIfNotEquals(key.Length, KeySize, nameof(key));

        key.CopyTo(_key);

        _counter = counter;
        _rounds = rounds;
    }

    private KeyBuffer _key;
    private BlockBuffer _buffer;
    private UInt256 _counter;

    private int _bufferOffset = ValuesPerBlock;
    
    /// <summary>Returns the next unsigned 64-bit value.</summary>
    public override ulong NextUInt64()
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
    public void Advance(UInt256 steps)
    {
        if (!CounterAdvance.Advance(ref _counter, ref _bufferOffset, ValuesPerBlock, steps))
            return;

        GenerateBlock();
        unchecked { _counter++; }
    }

    /// <summary>Advances the counter by the supplied number of output blocks.</summary>
    /// <param name="blocks">Number of complete output blocks to skip.</param>
    public void AdvanceBlocks(UInt256 blocks)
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
            var x0 = (ulong)_counter.Low;
            var x1 = (ulong)(_counter.Low >> 64);
            var x2 = (ulong)_counter.High;
            var x3 = (ulong)(_counter.High >> 64);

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
    private static void Round(ref ulong x0, ref ulong x1, ref ulong x2, ref ulong x3, ulong key0, ulong key1)
    {
        var high0 = Math.BigMul(x0, Multiplier1, out var low0);
        var high1 = Math.BigMul(x2, Multiplier2, out var low1);

        x0 = high1 ^ x1 ^ key0;
        x1 = low1;

        x2 = high0 ^ x3 ^ key1;
        x3 = low0;
    }
}