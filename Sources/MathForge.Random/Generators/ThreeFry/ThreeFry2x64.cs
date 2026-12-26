using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Random.Seeding;

namespace MathForge.Random.Generators.ThreeFry;

/// <summary>
/// A ThreeFry2x64 counter-based pseudo-random number generator with a 128-bit counter and a 128-bit key.
/// </summary>
/// <remarks>
/// Based on the Random123 algorithm described in <see href="https://random123.com/papers/random123sc11.pdf">
/// Parallel Random Numbers: As Easy as 1, 2, 3</see>.
/// Uses an addition-rotation-XOR (ARX) construction
/// derived from the Threefish block cipher.
/// This implementation uses 20 rounds by default.
/// The initial key is generated using deterministic seed expansion.
/// This generator is not intended for cryptographic applications.
/// </remarks>
/// <seealso href="https://bashtage.github.io/randomgen/devel/bit_generators/threefry.html"/>
public sealed class ThreeFry2x64 : Random64, ICounterBasedRandom<UInt128>
{
    [InlineArray(ExpandedKeySize)]
    private struct KeyBuffer
    {
        private ulong _element0;
    }

    [InlineArray(ValuesPerBlock)]
    private struct BlockBuffer
    {
        private ulong _element0;
    }
    
    private const int ValuesPerBlock = 2;
    private const int KeySize = 2;
    private const int ExpandedKeySize = KeySize + 1;

    private const int DefaultRounds = 20;
    private const int KeyInjectionInterval = 4;
    private const int RotationMask = 7;

    private const ulong KeyParity = 0x1BD11BDAA9FC1A22UL;

    private static ReadOnlySpan<int> Rotations =>
    [
        16, 42, 12, 31,
        16, 32, 24, 21
    ];

    private readonly int _rounds;
    
    /// <summary>Initializes ThreeFry2x64 with a seed obtained from the system random source.</summary>
    public ThreeFry2x64() : this(RandomSeed.Create64()) { }

    /// <summary>Initializes a reproducible ThreeFry2x64 stream from the supplied seed.</summary>
    /// <param name="seed">Seed used to reproduce the initial state.</param>
    /// <param name="counter">Initial block counter.</param>
    /// <param name="rounds">Number of rounds used to generate a block.</param>
    public ThreeFry2x64(ulong seed, UInt128 counter = default, int rounds = DefaultRounds) : this(RandomSeed.Expand64(seed, KeySize), counter, rounds) { }

    /// <summary>Initializes ThreeFry2x64 from explicit key material and the supplied stream parameters.</summary>
    /// <param name="key">Key material used to initialize the generator.</param>
    /// <param name="counter">Initial block counter.</param>
    /// <param name="rounds">Number of rounds used to generate a block.</param>
    public ThreeFry2x64(ReadOnlySpan<ulong> key, UInt128 counter = default, int rounds = DefaultRounds)
    {
        MathGuard.ThrowIfNegativeOrZero(rounds);
        MathGuard.ThrowIfNotEquals(key.Length, KeySize, nameof(key));

        key.CopyTo(_key);

        _key[2] = KeyParity ^ key[0] ^ key[1];
        
        _counter = counter;
        _rounds = rounds;
    }
    
    private KeyBuffer _key;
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
            var x = (ulong)_counter + _key[0];
            var y = (ulong)(_counter >> 64) + _key[1];

            for (var index = 0; index < _rounds; index++)
            {
                Mix(ref x, ref y, Rotations[index & RotationMask]);

                var round = index + 1;

                if (round % KeyInjectionInterval != 0)
                    continue;

                var injection = round / KeyInjectionInterval;

                x += _key[injection % ExpandedKeySize];
                y += _key[(injection + 1) % ExpandedKeySize] + (ulong)injection;
            }

            _buffer[0] = x;
            _buffer[1] = y;
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void Mix(ref ulong x, ref ulong y, int rotation)
    {
        unchecked
        {
            x += y;
            y = BitOperations.RotateLeft(y, rotation) ^ x;
        }
    }
}