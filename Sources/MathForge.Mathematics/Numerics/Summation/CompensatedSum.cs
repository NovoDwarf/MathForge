using System.Numerics;

namespace MathForge.Numerics.Summation;

/// <summary>Accumulates floating-point terms with a correction for low-order rounding error.</summary>
/// <typeparam name="T">Numeric type of the components.</typeparam>
public struct CompensatedSum<T> where T : IFloatingPointIeee754<T>
{
	private T _compensation = T.Zero;

	/// <summary>Starts a new sum with zero accumulated rounding error.</summary>
	public CompensatedSum() { }

	/// <summary>Gets the accumulated sum including its rounding correction.</summary>
	public T Value { get; private set; } = T.Zero;

	/// <summary>Accumulates a term while tracking rounding error.</summary>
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

		_compensation = (next - Value) - corrected;

		Value = next;
	}

	/// <summary>Clears the accumulated sum and its rounding correction.</summary>
	public void Reset()
	{
		Value = T.Zero;
		_compensation = T.Zero;
	}
}