using System.Numerics;
using MathForge.Nonsense.Plecatives;
using MathForge.Numerics;

namespace MathForge.Nonsense.Pleccatives;

public static class Pleccative
{
	public static Pleccative<T> Positive<T>(T value) 
		where T : INumber<T> => new(value, PleccativeSign.Positive);
	
	public static Pleccative<T> Negative<T>(T value) 
		where T : INumber<T> => new(value, PleccativeSign.Negative);
	
	public static Pleccative<T> Plecative<T>(T value) 
		where T : INumber<T> => new(value, PleccativeSign.Pleccative);
	
	public static Pleccative<T> New<T>(T value, PleccativeSign sign) 
		where T : INumber<T> => new(value, sign);
}

public readonly struct Pleccative<T> where T : INumber<T>
{
	public Pleccative(T magnitude, PleccativeSign sign)
	{
		Magnitude = magnitude;
		Sign = sign;
	}

	public T Magnitude { get; }

	public PleccativeSign Sign { get; }

	public int Phase => (int)Sign;
	
	public Pleccative<T> Rotate(int rotation)
	{ 
		var phase = Shift(Phase, rotation);
		return new Pleccative<T>(Magnitude, phase);
	}
	
	public static Pleccative<T> operator +(Pleccative<T> a, Pleccative<T> b)
	{
		if (a.Sign == b.Sign)
			return new Pleccative<T>(a.Magnitude + b.Magnitude, a.Sign);

		return NumericUtils.GreaterThanOrEqual(a.Magnitude, b.Magnitude)
			? new Pleccative<T>(a.Magnitude - b.Magnitude, a.Sign)
			: new Pleccative<T>(b.Magnitude - a.Magnitude, b.Sign);
	}
	
	public static Pleccative<T> operator *(Pleccative<T> a, Pleccative<T> b)
	{
		var phase = Shift(a.Phase, b.Phase);
		return new Pleccative<T>(a.Magnitude * b.Magnitude, phase);
	}
	
	public static Pleccative<T> operator -(Pleccative<T> a, Pleccative<T> b)
		=> a + -b;

	public static Pleccative<T> operator |(Pleccative<T> a, Pleccative<T> b)
		=> a + ~b;
	
	public static Pleccative<T> operator -(Pleccative<T> value)
		=> value.Rotate(1);

	public static Pleccative<T> operator ~(Pleccative<T> value)
		=> value.Rotate(2);

	private static PleccativeSign Shift(int origin, int shift) 
		=> (PleccativeSign)((origin + shift) % 3);
}