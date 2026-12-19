using System.Numerics;
using MathForge.Noise.Abstractions.Options;

namespace MathForge.Noise.Value;

public sealed record ValueNoiseOptions<T> : HashNoiseOptions<T>
	where T : IFloatingPointIeee754<T>;