using System.Numerics;
using MathForge.Noise.Abstractions.Options;

namespace MathForge.Noise.Spectral;

public sealed record WhiteNoiseOptions<T> : HashNoiseOptions<T>
	where T : IFloatingPointIeee754<T>;