using System.Numerics;

namespace MathForge.Numerical.Summation;

public struct CompensatedSum<T> where T : IFloatingPointIeee754<T>
{
	private T _compensation = T.Zero;

	public CompensatedSum() { }

	public T Value { get; private set; } = T.Zero;

	public void Add(T value)
	{
		if (!T.IsFinite(Value) || !T.IsFinite(value))
		{
			Value += value;
			_compensation = T.Zero;
			return;
		}

		var corrected = value - _compensation;
		var next = Value + corrected;

		if (!T.IsFinite(next))
		{
			Value = next;
			_compensation = T.Zero;
			return;
		}

		_compensation =
			(next - Value) - corrected;

		Value = next;
	}

	public void Reset()
	{
		Value = T.Zero;
		_compensation = T.Zero;
	}
}