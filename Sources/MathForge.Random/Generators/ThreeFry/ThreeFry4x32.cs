using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Random.Seeding;

namespace MathForge.Random.Generators.ThreeFry;

/// <summary>
/// A ThreeFry4x32 counter-based pseudo-random number generator with a 128-bit counter and a 128-bit key.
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
public sealed class ThreeFry4x32 : Random32, ICounterBasedRandom<UInt128>
{
    [InlineArray(ExpandedKeySize)]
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
    private const int KeySize = 4;
    private const int ExpandedKeySize = KeySize + 1;

    private const int DefaultRounds = 20;
    private const int KeyInjectionInterval = 4;
    private const int RotationMask = 7;

    private const uint KeyParity = 0x1BD11BDAU;

    private static ReadOnlySpan<int> Rotations1 =>
    [
        10, 11, 13, 23,
        6, 17, 25, 18
    ];

    private static ReadOnlySpan<int> Rotations2 =>
    [
        26, 21, 27, 5,
        20, 11, 10, 20
    ];
    
    private readonly int _rounds;
    
    /// <summary>Initializes ThreeFry4x32 with a seed obtained from the system random source.</summary>
    public ThreeFry4x32() : this(RandomSeed.Create64()) { }

    /// <summary>Initializes a reproducible ThreeFry4x32 stream from the supplied seed.</summary>
    /// <param name="seed">Seed used to reproduce the initial state.</param>
    /// <param name="counter">Initial block counter.</param>
    /// <param name="rounds">Number of rounds used to generate a block.</param>
    public ThreeFry4x32(ulong seed, UInt128 counter = default, int rounds = DefaultRounds) : this(RandomSeed.Expand32(seed, KeySize), counter, rounds) { }

    /// <summary>Initializes ThreeFry4x32 from explicit key material and the supplied stream parameters.</summary>
    /// <param name="key">Key material used to initialize the generator.</param>
    /// <param name="counter">Initial block counter.</param>
    /// <param name="rounds">Number of rounds used to generate a block.</param>
    public ThreeFry4x32(ReadOnlySpan<uint> key, UInt128 counter = default, int rounds = DefaultRounds)
    {
        MathGuard.ThrowIfNegativeOrZero(rounds);
        MathGuard.ThrowIfNotEquals(key.Length, KeySize, nameof(key));

        key.CopyTo(_key);

        _key[4] = KeyParity ^ key[0] ^ key[1] ^ key[2] ^ key[3];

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
            var x0 = (uint)_counter + _key[0];
            var x1 = (uint)(_counter >> 32) + _key[1];
            var x2 = (uint)(_counter >> 64) + _key[2];
            var x3 = (uint)(_counter >> 96) + _key[3];

            for (var index = 0; index < _rounds; index++)
            {
                var rotationIndex = index & RotationMask;

                Mix(ref x0, ref x1, Rotations1[rotationIndex]);
                Mix(ref x2, ref x3, Rotations2[rotationIndex]);

                (x1, x3) = (x3, x1);

                var round = index + 1;

                if (round % KeyInjectionInterval != 0)
                    continue;

                var injection = round / KeyInjectionInterval;

                x0 += _key[injection % ExpandedKeySize];
                x1 += _key[(injection + 1) % ExpandedKeySize];
                x2 += _key[(injection + 2) % ExpandedKeySize];
                x3 += _key[(injection + 3) % ExpandedKeySize]
                      + (uint)injection;
            }

            _buffer[0] = x0;
            _buffer[1] = x1;
            _buffer[2] = x2;
            _buffer[3] = x3;
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void Mix(ref uint x, ref uint y, int rotation)
    {
        unchecked
        {
            x += y;
            y = BitOperations.RotateLeft(y, rotation) ^ x;
        }
    }
}