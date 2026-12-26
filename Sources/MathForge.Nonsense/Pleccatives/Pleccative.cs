using System.Numerics;
using MathForge.Nonsense.Plecatives;
using MathForge.Numerics;

namespace MathForge.Nonsense.Pleccatives;

/// <summary>Represents a magnitude with one of three cyclic phases.</summary>
public static class Pleccative
{
	/// <summary>Selects the positive phase.</summary>
	/// <typeparam name="T">Numeric representation of the magnitude.</typeparam>
	public static Pleccative<T> Positive<T>(T value) 
		where T : INumber<T> => new(value, PleccativeSign.Positive);
	
	/// <summary>Selects the negative phase.</summary>
	/// <typeparam name="T">Numeric representation of the magnitude.</typeparam>
	public static Pleccative<T> Negative<T>(T value) 
		where T : INumber<T> => new(value, PleccativeSign.Negative);
	
	/// <summary>Creates a value in the third phase.</summary>
	/// <typeparam name="T">Numeric representation of the magnitude.</typeparam>
	public static Pleccative<T> Plecative<T>(T value) 
		where T : INumber<T> => new(value, PleccativeSign.Pleccative);
	
	/// <summary>Creates a value from a magnitude and an explicit phase.</summary>
	/// <typeparam name="T">Numeric representation of the magnitude.</typeparam>
	public static Pleccative<T> New<T>(T value, PleccativeSign sign) 
		where T : INumber<T> => new(value, sign);
}

/// <summary>Represents a magnitude with one of three cyclic phases.</summary>
/// <typeparam name="T">Numeric representation of the magnitude.</typeparam>
public readonly struct Pleccative<T> where T : INumber<T>
{
	/// <summary>Pairs the supplied magnitude with a cyclic phase.</summary>
	public Pleccative(T magnitude, PleccativeSign sign)
	{
		Magnitude = magnitude;
		Sign = sign;
	}

	/// <summary>Gets the magnitude independent of the current phase.</summary>
	public T Magnitude { get; }

	/// <summary>Gets the current phase label.</summary>
	public PleccativeSign Sign { get; }

	/// <summary>Gets the integer representation of the current phase.</summary>
	public int Phase => (int)Sign;
	
	/// <summary>Returns the vector rotated in the plane.</summary>
	public Pleccative<T> Rotate(int rotation)
	{ 
		var phase = Shift(Phase, rotation);
		return new Pleccative<T>(Magnitude, phase);
	}
	
	/// <summary>Combines magnitudes according to their relative phases.</summary>
	public static Pleccative<T> operator +(Pleccative<T> a, Pleccative<T> b)
	{
		if (a.Sign == b.Sign)
			return new Pleccative<T>(a.Magnitude + b.Magnitude, a.Sign);

		return NumericUtils.GreaterThanOrEqual(a.Magnitude, b.Magnitude)
			? new Pleccative<T>(a.Magnitude - b.Magnitude, a.Sign)
			: new Pleccative<T>(b.Magnitude - a.Magnitude, b.Sign);
	}
	
	/// <summary>Multiplies magnitudes and combines the phases cyclically.</summary>
	public static Pleccative<T> operator *(Pleccative<T> a, Pleccative<T> b)
	{
		var phase = Shift(a.Phase, b.Phase);
		return new Pleccative<T>(a.Magnitude * b.Magnitude, phase);
	}
	
	/// <summary>Adds the negated second value to the first.</summary>
	public static Pleccative<T> operator -(Pleccative<T> a, Pleccative<T> b)
		=> a + -b;

	/// <summary>Combines the first value with the phase-rotated second value.</summary>
	public static Pleccative<T> operator |(Pleccative<T> a, Pleccative<T> b)
		=> a + ~b;
	
	/// <summary>Rotates the phase by one step.</summary>
	public static Pleccative<T> operator -(Pleccative<T> value)
		=> value.Rotate(1);

	/// <summary>Rotates the phase in the reverse direction.</summary>
	public static Pleccative<T> operator ~(Pleccative<T> value)
		=> value.Rotate(2);

	private static PleccativeSign Shift(int origin, int shift) 
		=> (PleccativeSign)((origin + shift) % 3);
}