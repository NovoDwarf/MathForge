using System.Numerics;
using MathForge.Noises.Abstractions.Options;

namespace MathForge.Noises.Value;

public sealed record ValueNoiseOptions<T> : HashNoiseOptions<T>
	where T : IFloatingPointIeee754<T>;