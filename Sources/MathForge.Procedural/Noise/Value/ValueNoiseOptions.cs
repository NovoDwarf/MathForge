using System.Numerics;
using MathForge.Noise.Abstractions.Options;

namespace MathForge.Noise.Value;

/// <summary>Configures value noise.</summary>
/// <typeparam name="T">Numeric representation of sampling coordinates and values.</typeparam>
public sealed record ValueNoiseOptions<T> : HashNoiseOptions<T>
	where T : IFloatingPointIeee754<T>;