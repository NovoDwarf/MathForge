using System.Numerics;
using MathForge.Noise.Abstractions.Scalar;
using MathForge.Noise.Abstractions.Vector;
using MathForge.Noise.Infrastructure;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Noise.Geometry;

public sealed class CurlNoise2D<T> : IVectorNoise2D<T>
	where T : IFloatingPointIeee754<T>
{
	private readonly INoise2D<T> _noise;
	private readonly CurlNoiseOptions<T> _options;

	private readonly T _epsilon;
	private readonly T _factor;

	public CurlNoise2D(
		INoise2D<T> noise,
		CurlNoiseOptions<T>? options = null)
	{
		ArgumentNullException.ThrowIfNull(noise);

		_noise = noise;
		_options = options ?? new();

		_epsilon = _options.Epsilon;

		MathGuard.ThrowIfOutOfRange(!T.IsFinite(_epsilon) || _epsilon <= T.Zero, MathGuardExceptionKind.OutOfRangeDefault, nameof(options.Epsilon), null);

		_factor = _options.Amplitude * _options.Scale
		          / (Numbers<T>.Two * _epsilon);
	}

	public (T X, T Y) Sample(T x, T y)
	{
		x = NoiseTransform<T>.Coordinate(
			x, _options.Scale, _options.Offset.X);

		y = NoiseTransform<T>.Coordinate(
			y, _options.Scale, _options.Offset.Y);

		var dx = _noise.Sample(x + _epsilon, y)
		         - _noise.Sample(x - _epsilon, y);

		var dy = _noise.Sample(x, y + _epsilon)
		         - _noise.Sample(x, y - _epsilon);

		return (
			dy * _factor,
			-dx * _factor
		);
	}
}