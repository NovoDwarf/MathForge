using System.Numerics;
using MathForge.Noise.Abstractions.Options;

namespace MathForge.Noise.Spectral;

/// <summary>Configures white noise.</summary>
/// <typeparam name="T">Numeric representation of sampling coordinates and values.</typeparam>
public sealed record WhiteNoiseOptions<T> : HashNoiseOptions<T>
	where T : IFloatingPointIeee754<T>;