using System.Numerics;
using MathForge.Noises.Abstractions.Options;

namespace MathForge.Noises.Spectral.Options;

public sealed record VioletNoiseOptions<T> : HashNoiseOptions<T> where T : IFloatingPointIeee754<T>
{
	public int Octaves { get; init; } = 8;
}