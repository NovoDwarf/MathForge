using System.Numerics;

namespace MathForge.Noises.Geometry;

public sealed record CurlNoiseOptions<T> where T : IFloatingPointIeee754<T>
{
	public T Scale { get; init; } = T.One;

	public T Amplitude { get; init; } = T.One;

	public (T X, T Y, T Z) Offset { get; init; } = (T.Zero, T.Zero, T.Zero);

	public T Epsilon { get; init; } = T.CreateChecked(0.01);
}