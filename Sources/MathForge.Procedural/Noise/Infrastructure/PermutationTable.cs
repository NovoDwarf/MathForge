using System.Runtime.CompilerServices;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Random.Generators.SplitMix;
using MathForge.Random.Sampling;

namespace MathForge.Noise.Infrastructure;

/// <summary>Stores a shuffled index table for repeatable lattice hashing.</summary>
public sealed class PermutationTable
{
	private readonly int[] _table;
	private readonly int _mask;

	/// <summary>Gets the size of the underlying permutation.</summary>
	public int Size { get; }

	/// <summary>Shuffles the specified number of entries to initialize the lattice lookup.</summary>
	public PermutationTable(int size = 256, ulong seed = 0) : this((IRandom)new SplitMix64(seed), size) { }

	/// <summary>Shuffles the specified number of entries to initialize the lattice lookup.</summary>
	public PermutationTable(IRandom generator, int size = 256)
	{
		MathGuard.ThrowIfNull(generator);
		MathGuard.ThrowIfNotPowerOfTwo(size);

		Size = size;

		_table = new int[checked(size * 2)];
		_mask = _table.Length - 1;
		
		var permutation = _table.AsSpan(0, size);

		for (var i = 0; i < size; i++)
			permutation[i] = i;

		FisherYatesShuffle.Shuffle(permutation, generator);

		permutation.CopyTo(_table.AsSpan(size));
	}

	/// <summary>Looks up the permuted index for a lattice coordinate.</summary>
	public int this[int index]
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get => _table[index & _mask];
	}

	/// <summary>Combines lattice indices into a repeatable permutation lookup.</summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int Hash(int x) => this[x];

	/// <summary>Combines lattice indices into a repeatable permutation lookup.</summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int Hash(int x, int y) => this[unchecked(this[x] + y)];

	/// <summary>Combines lattice indices into a repeatable permutation lookup.</summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int Hash(int x, int y, int z) => this[unchecked(Hash(x, y) + z)];

	/// <summary>Combines lattice indices into a repeatable permutation lookup.</summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int Hash(int x, int y, int z, int w) => this[unchecked(Hash(x, y, z) + w)];
}