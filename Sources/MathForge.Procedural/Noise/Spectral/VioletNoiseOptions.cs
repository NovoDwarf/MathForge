using System.Numerics;
using MathForge.Noise.Abstractions.Options;

namespace MathForge.Noise.Spectral;

public sealed record VioletNoiseOptions<T> : HashNoiseOptions<T> where T : IFloatingPointIeee754<T>
{
	public int Octaves { get; init; } = 8;
}