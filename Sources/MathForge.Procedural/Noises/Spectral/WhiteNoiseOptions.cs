using System.Numerics;
using MathForge.Noises.Abstractions.Options;

namespace MathForge.Noises.Spectral.Options;

public sealed record WhiteNoiseOptions<T> : HashNoiseOptions<T>
	where T : IFloatingPointIeee754<T>;