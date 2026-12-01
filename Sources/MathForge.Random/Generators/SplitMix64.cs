using MathForge.Random.Abstractions;

namespace MathForge.Random.Generators;

using System.Runtime.CompilerServices;

public sealed class SplitMix64 : Random64
{
	private const ulong Gamma = 0x9E3779B97F4A7C15UL;
	private const ulong Multiplier1 = 0xBF58476D1CE4E5B9UL;
	private const ulong Multiplier2 = 0x94D049BB133111EBUL;

	private ulong _state;

	public SplitMix64(long seed = 0)
	{
		_state = unchecked((ulong)seed);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override ulong NextUInt64()
	{
		unchecked
		{
			_state += Gamma;

			var z = _state;

			z = (z ^ (z >> 30)) * Multiplier1;
			z = (z ^ (z >> 27)) * Multiplier2;

			return z ^ (z >> 31);
		}
	}
}