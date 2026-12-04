using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Hashing.Abstractions;
using MathForge.Noises.Abstractions;
using MathForge.Noises.Abstractions.Scalar;
using MathForge.Noises.Infrastructure;
using MathForge.Numerics.Exceptions;
using MathForge.Utilities;

namespace MathForge.Noises.Value;

public sealed partial class ValueNoise<T> : INoise1D<T>, INoise2D<T>, INoise3D<T>, INoise4D<T>
	where T : IFloatingPointIeee754<T>
{
	private readonly ValueNoiseOptions<T> _options;
	private readonly IHash64 _hash;
	private readonly ulong _seed;

	public ValueNoise(ValueNoiseOptions<T>? options = null)
	{
		_options = options ?? new();
		_hash = _options.Hash;
		_seed = _options.ResolveSeed();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private long GetCell(ref T coordinate, T offset)
	{
		coordinate = NoiseTransform<T>.Coordinate(coordinate, _options.Scale, offset);

		MathArgumentException.ThrowIfNotFinite(coordinate);

		var floor = T.Floor(coordinate);

		coordinate -= floor;

		return long.CreateChecked(floor);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private ulong Hash(ulong seed, long cell) => _hash.Combine(seed, unchecked((ulong)cell));

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private T Value(ulong hash) => RandomConvert.ToSigned<T>(hash);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private T Output(T value) => NoiseTransform<T>.Output(value, _options);
}