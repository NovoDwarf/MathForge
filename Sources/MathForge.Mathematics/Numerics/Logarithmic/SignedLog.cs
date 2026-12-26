using System.Numerics;

namespace MathForge.Numerics.Logarithmic;

/// <summary>
/// Represents a signed real value in logarithmic space.
/// </summary>
/// <typeparam name="T">The floating-point type.</typeparam>
public readonly record struct SignedLog<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>The sign of the represented value.</summary>
	public T Sign { get; }

	/// <summary>The natural logarithm of the absolute value.</summary>
	public T LogMagnitude => IsZero ? T.NegativeInfinity : field;

	/// <summary>Indicates whether the represented value is zero.</summary>
	public bool IsZero => T.IsZero(Sign);

	/// <summary>Indicates whether the represented value is undefined.</summary>
	public bool IsNaN => T.IsNaN(Sign) || T.IsNaN(LogMagnitude);

	/// <summary>The logarithmic representation of zero.</summary>
	public static SignedLog<T> Zero => default;

	/// <summary>The logarithmic representation of one.</summary>
	public static SignedLog<T> One => new(T.One, T.Zero);

	/// <summary>The logarithmic representation of negative one.</summary>
	public static SignedLog<T> NegativeOne => new(-T.One, T.Zero);

	/// <summary>An undefined logarithmic value.</summary>
	public static SignedLog<T> NaN => new(T.NaN, T.NaN);

	/// <summary>Constructs a signed quantity from its sign and logarithmic magnitude.</summary>
	public SignedLog(T sign, T logMagnitude)
	{
		if (T.IsNaN(sign) || T.IsNaN(logMagnitude))
		{
			Sign = T.NaN;
			LogMagnitude = T.NaN;
			return;
		}

		if (T.IsZero(sign) || T.IsNegativeInfinity(logMagnitude))
		{
			Sign = T.Zero;
			LogMagnitude = T.Zero;
			return;
		}

		Sign = T.CopySign(T.One, sign);
		LogMagnitude = logMagnitude;
	}

	/// <summary>
	/// Creates a signed logarithmic value from a real value.
	/// </summary>
	[Pure]
	public static SignedLog<T> FromValue(T value)
	{
		if (T.IsNaN(value))
			return NaN;

		if (T.IsZero(value))
			return Zero;

		return new SignedLog<T>(T.CopySign(T.One, value), T.Log(T.Abs(value)));
	}

	/// <summary>
	/// Converts the logarithmic representation to a real value.
	/// </summary>
	[Pure]
	public T ToValue()
	{
		if (IsNaN)
			return T.NaN;

		if (IsZero)
			return T.Zero;

		return T.CopySign(T.Exp(LogMagnitude), Sign);
	}

	/// <summary>
	/// Scales the value by a positive logarithmic factor.
	/// </summary>
	[Pure]
	public SignedLog<T> Scale(T logScale)
	{
		if (IsNaN || T.IsNaN(logScale))
			return NaN;

		if (IsZero)
			return T.IsPositiveInfinity(logScale) ? NaN : Zero;

		return new SignedLog<T>(Sign, LogMagnitude + logScale);
	}

	#region Operators

	/// <summary>Returns the additive inverse of the operand.</summary>
	public static SignedLog<T> operator -(SignedLog<T> value)
		=> new(-value.Sign, value.LogMagnitude);

	/// <summary>Adds the two operands.</summary>
	public static SignedLog<T> operator +(SignedLog<T> left, SignedLog<T> right)
	{
		if (left.IsNaN || right.IsNaN)
			return NaN;

		if (left.IsZero)
			return right;

		if (right.IsZero)
			return left;

		if (NumericUtils.AreEqual(left.Sign, right.Sign))
			return new SignedLog<T>(left.Sign, LogMath.LogAddExp(left.LogMagnitude, right.LogMagnitude));
		
		if (NumericUtils.AreEqual(left.LogMagnitude, right.LogMagnitude))
			return T.IsPositiveInfinity(left.LogMagnitude) ? NaN : Zero;
		
		return NumericUtils.GreaterThan(left.LogMagnitude, right.LogMagnitude)
			? new SignedLog<T>(left.Sign, LogMath.LogSubtractExp(left.LogMagnitude, right.LogMagnitude))
			: new SignedLog<T>(right.Sign, LogMath.LogSubtractExp(right.LogMagnitude, left.LogMagnitude));
	}

	/// <summary>Subtracts the right operand from the left.</summary>
	public static SignedLog<T> operator -(SignedLog<T> left, SignedLog<T> right) 
		=> left + (-right);

	/// <summary>Multiplies the two operands.</summary>
	public static SignedLog<T> operator *(SignedLog<T> left, SignedLog<T> right)
	{
		if (left.IsNaN || right.IsNaN)
			return NaN;

		if (left.IsZero || right.IsZero)
		{
			return T.IsPositiveInfinity(left.LogMagnitude) || T.IsPositiveInfinity(right.LogMagnitude)
				? NaN
				: Zero;
		}

		return new SignedLog<T>(left.Sign * right.Sign, left.LogMagnitude + right.LogMagnitude);
	}

	/// <summary>Divides the left operand by the right.</summary>
	public static SignedLog<T> operator /(SignedLog<T> left, SignedLog<T> right)
	{
		if (left.IsNaN || right.IsNaN)
			return NaN;

		if (right.IsZero)
			return left.IsZero ? NaN : new SignedLog<T>(left.Sign, T.PositiveInfinity);
		

		if (left.IsZero)
			return Zero;

		return new SignedLog<T>(left.Sign * right.Sign, left.LogMagnitude - right.LogMagnitude);
	}

	#endregion
}