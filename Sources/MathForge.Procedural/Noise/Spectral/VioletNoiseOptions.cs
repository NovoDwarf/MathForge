using System.Numerics;
using MathForge.Noise.Abstractions.Options;

namespace MathForge.Noise.Spectral;

/// <summary>Configures violet noise.</summary>
/// <typeparam name="T">Numeric representation of sampling coordinates and values.</typeparam>
public sealed record VioletNoiseOptions<T> : HashNoiseOptions<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Gets the number of frequency layers to combine.</summary>
	public int Octaves { get; init; } = 8;
}