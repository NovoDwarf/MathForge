using System.Numerics;
using MathForge.Noise.Abstractions.Options;
using MathForge.Numerics.Constants;

namespace MathForge.Noise.Fractal;

/// <summary>Configures fractal noise.</summary>
/// <typeparam name="T">Numeric representation of sampling coordinates and values.</typeparam>
public record FractalNoiseOptions<T> : ScalarNoiseOptions<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Gets the number of frequency layers to combine.</summary>
	public int Octaves { get; init; } = 6;

	/// <summary>Gets the amplitude multiplier between successive octaves.</summary>
	public T Persistence { get; init; } = Fractions<T>.Half;

	/// <summary>Gets the frequency multiplier between successive octaves.</summary>
	public T Lacunarity { get; init; } = Numbers<T>.Two;

	/// <summary>Selects the octave combination rule.</summary>
	public FractalType Type { get; init; } = FractalType.FBM;

	/// <summary>Scales the combined result by the accumulated octave amplitudes.</summary>
	public bool NormalizeAmplitude { get; init; } = true;
}