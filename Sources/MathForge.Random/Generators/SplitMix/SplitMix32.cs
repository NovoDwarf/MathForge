using System.Runtime.CompilerServices;
using MathForge.Hashing.Functions;
using MathForge.Random.Abstractions;
using MathForge.Random.Seeding;

namespace MathForge.Random.Generators.SplitMix;

public sealed class SplitMix32 : Random32
{
	private const uint Gamma = 0x9E3779B9U;

	private uint _state;

	public SplitMix32() : this(RandomSeed.Create32()) { }

	public SplitMix32(uint seed)
	{
		_state = seed;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override uint NextUInt32()
	{
		return SplitMix32Hash.Mix(unchecked(_state += Gamma));
	}
}