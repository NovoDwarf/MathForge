using System.Runtime.CompilerServices;
using MathForge.NumberTheory;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Random.Generators;
using MathForge.Random.Sampling;

namespace MathForge.Noises.Infrastructure;

public sealed class PermutationTable
{
	private readonly int[] _table;
	private readonly int _mask;

	public int Size { get; }

	public PermutationTable(int size = 256, ulong seed = 0) : this(new SplitMix64(seed), size) { }

	public PermutationTable(IRandom generator, int size = 256)
	{
		ArgumentNullException.ThrowIfNull(generator);
		MathArgumentException.ThrowIfNotPowerOfTwo(size);

		Size = size;

		_table = new int[checked(size * 2)];
		_mask = _table.Length - 1;
		
		var permutation = _table.AsSpan(0, size);

		for (var i = 0; i < size; i++)
			permutation[i] = i;

		FisherYatesShuffle.Shuffle(permutation, generator);

		permutation.CopyTo(_table.AsSpan(size));
	}

	public int this[int index]
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get => _table[index & _mask];
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int Hash(int x) => this[x];

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int Hash(int x, int y) => this[unchecked(this[x] + y)];

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int Hash(int x, int y, int z) => this[unchecked(Hash(x, y) + z)];

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int Hash(int x, int y, int z, int w) => this[unchecked(Hash(x, y, z) + w)];
}