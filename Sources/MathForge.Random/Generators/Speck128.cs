using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Random.Generators.SplitMix;
using MathForge.Random.Seeding;

namespace MathForge.Random.Generators;

/// <summary>
/// A SPECK128/256 counter-based pseudo-random number generator with a 128-bit block and a 256-bit key.
/// </summary>
/// <remarks>
/// Based on the SPECK block cipher described in the <see href="https://nsacyber.github.io/simon-speck/implementations/ImplementationGuide1.1.pdf">SIMON and SPECK Implementation Guide</see>.
/// Uses an addition-rotation-XOR (ARX) construction.
/// This implementation uses a 128-bit counter and 34 rounds by default.
/// When initialized with a seed, the key is generated using <see cref="SplitMix64"/>.
/// This implementation is intended for pseudo-random number generation rather than cryptographic applications.
/// </remarks>
/// <seealso href="https://bashtage.github.io/randomgen/bit_generators/speck128.html"/>
public sealed class Speck128 : Random64, ICounterBasedRandom<UInt128>, IAdvanceableRandom
{
    [InlineArray(ValuesPerBlock)]
    private struct BlockBuffer
    {
        private ulong _element0;
    }
    
    private const int ValuesPerBlock = 2;
    private const int KeySize = 4;
    private const int DefaultRounds = 34;

    private const int XRotation = 8;
    private const int YRotation = 3;
    
    private readonly ulong[] _roundKeys;
    
    public Speck128() : this(RandomSeed.Create64()) { }

    public Speck128(UInt128 counter, int rounds = DefaultRounds) : this(RandomSeed.Create64(), counter, rounds) { }

    public Speck128(ulong seed, UInt128 counter = default, int rounds = DefaultRounds) : this(RandomSeed.Expand64(seed, KeySize), counter, rounds) { }

    public Speck128(ReadOnlySpan<ulong> key, UInt128 counter = default, int rounds = DefaultRounds)
    {
        MathGuard.ThrowIfNegativeOrZero(rounds);
        MathGuard.ThrowIfNotEquals(key.Length, KeySize, nameof(key));

        _roundKeys = ExpandKey(key, rounds);
        _counter = counter;
    }
    
    private BlockBuffer _buffer;
    private UInt128 _counter;
    private int _bufferOffset = ValuesPerBlock;

    public override ulong NextUInt64()
    {
        if (_bufferOffset < ValuesPerBlock)
            return _buffer[_bufferOffset++];

        GenerateBlock();

        _counter = unchecked(_counter + 1);
        _bufferOffset = 0;

        return _buffer[_bufferOffset++];
    }
    
    public int BlockSize => ValuesPerBlock;

    public void Advance(UInt128 steps)
    {
        if (!CounterAdvance.Advance(ref _counter, ref _bufferOffset, ValuesPerBlock, steps))
            return;

        GenerateBlock();
        unchecked { _counter++; }
    }

    public void AdvanceBlocks(UInt128 blocks)
    {
        if (!CounterAdvance.AdvanceBlocks(ref _counter, _bufferOffset, ValuesPerBlock, blocks))
            return;

        GenerateBlock();
        unchecked { _counter++; }
    }

    public void Advance(ulong steps) => Advance((UInt128)steps);

    private void GenerateBlock()
    {
        var x = (ulong)(_counter >> 64);
        var y = unchecked((ulong)_counter);

        foreach (var roundKey in _roundKeys)
            Round(ref x, ref y, roundKey);

        _buffer[0] = y;
        _buffer[1] = x;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void Round(ref ulong x, ref ulong y, ulong roundKey)
    {
        unchecked
        {
            x = (BitOperations.RotateRight(x, XRotation) + y) ^ roundKey;
            y = BitOperations.RotateLeft(y, YRotation) ^ x;
        }
    }

    private static ulong[] ExpandKey(ReadOnlySpan<ulong> key, int rounds)
    {
        var roundKeys = new ulong[rounds];
        var currentKey = key[0];

        Span<ulong> state = stackalloc ulong[KeySize - 1];

        key[1..].CopyTo(state);

        for (var index = 0; index < rounds; index++)
        {
            roundKeys[index] = currentKey;

            if (index == rounds - 1)
                break;

            var stateIndex = index % state.Length;

            Round(ref state[stateIndex], ref currentKey, (ulong)index);
        }

        return roundKeys;
    }
}