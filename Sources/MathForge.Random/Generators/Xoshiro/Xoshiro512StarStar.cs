using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Random.Generators.SplitMix;
using MathForge.Random.Seeding;

namespace MathForge.Random.Generators.Xoshiro;
/// <summary>
/// David Blackman and Sebastiano Vigna's Xoshiro512** pseudo-random number generator with a 512-bit state.
/// </summary>
/// <remarks>
/// Based on the <see href="https://prng.di.unimi.it/xoshiro512starstar.c"> original implementation</see>.
/// The initial state is generated using <see cref="SplitMix64"/>.
/// </remarks>
/// <seealso href="https://prng.di.unimi.it/"/>
public sealed class Xoshiro512StarStar : Random64, ILongJumpableRandom
{
    private const int StateSize = 8;

    private const ulong ScramblerMultiplier1 = 5;
    private const ulong ScramblerMultiplier2 = 9;
    private const int ScramblerRotation = 7;

    private const int StateShift = 11;
    private const int StateRotation = 21;

    private static ReadOnlySpan<ulong> JumpCoefficients =>
    [
        0x33ED89B6E7A353F9UL,
        0x760083D7955323BEUL,
        0x2837F2FBB5F22FAEUL,
        0x4B8C5674D309511CUL,
        0xB11AC47A7BA28C25UL,
        0xF1BE7667092BCC1CUL,
        0x53851EFDB6DF0AAFUL,
        0x1EBBC8B23EAF25DBUL
    ];

    private static ReadOnlySpan<ulong> LongJumpCoefficients =>
    [
        0x11467FEF8F921D28UL,
        0xA2A819F2E79C8EA8UL,
        0xA8299FC284B3959AUL,
        0xB4D347340CA63EE1UL,
        0x1CB0940BEDBFF6CEUL,
        0xD956C5C4FA1F8E17UL,
        0x915E38FD4EDA93BCUL,
        0x5B3CCDFA5D7DACA5UL
    ];

    [InlineArray(StateSize)]
    private struct StateBuffer
    {
        private ulong _element0;
    }

    private StateBuffer _state;

    /// <summary>Initializes Xoshiro512StarStar with a seed obtained from the system random source.</summary>
    public Xoshiro512StarStar() : this(RandomSeed.Create64()) { }

    /// <summary>Initializes a reproducible Xoshiro512StarStar stream from the supplied seed.</summary>
    /// <param name="seed">Seed used to reproduce the initial state.</param>
    public Xoshiro512StarStar(ulong seed)
    {
        RandomSeed.Expand64(seed, _state);
    }

    /// <summary>Initializes Xoshiro512StarStar from explicit generator state.</summary>
    /// <param name="state">Explicit initial generator state.</param>
    public Xoshiro512StarStar(ReadOnlySpan<ulong> state)
    {
        MathGuard.ThrowIfNotEquals(state.Length, StateSize, nameof(state));

        ulong combined = 0;

        foreach (var value in state)
            combined |= value;

        MathGuard.ThrowIfZero(combined, message: "Random state must not be all zero.");

        state.CopyTo(_state);
    }

    /// <summary>Returns the next unsigned 64-bit value.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override ulong NextUInt64()
    {
        unchecked
        {
            var result = BitOperations.RotateLeft(_state[1] * ScramblerMultiplier1, ScramblerRotation) * ScramblerMultiplier2;
            var shifted = _state[1] << StateShift;

            _state[2] ^= _state[0];
            _state[5] ^= _state[1];
            _state[1] ^= _state[2];
            _state[7] ^= _state[3];
            _state[3] ^= _state[4];
            _state[4] ^= _state[5];
            _state[0] ^= _state[6];
            _state[6] ^= _state[7];

            _state[6] ^= shifted;
            _state[7] = BitOperations.RotateLeft(_state[7], StateRotation);

            return result;
        }
    }

    /// <summary>
    /// Advances the generator state by 2^256 steps.
    /// </summary>
    public void Jump()
        => JumpCore(JumpCoefficients);

    /// <summary>
    /// Advances the generator state by 2^384 steps.
    /// </summary>
    public void LongJump()
        => JumpCore(LongJumpCoefficients);

    private void JumpCore(ReadOnlySpan<ulong> coefficients)
    {
        Span<ulong> accumulator = stackalloc ulong[StateSize];
        accumulator.Clear();

        foreach (var coefficient in coefficients)
        {
            for (var bit = 0; bit < Bits.Bits64; bit++)
            {
                if ((coefficient & (1UL << bit)) != 0)
                {
                    for (var index = 0; index < StateSize; index++)
                        accumulator[index] ^= _state[index];
                }

                NextUInt64();
            }
        }

        accumulator.CopyTo(_state);
    }
}