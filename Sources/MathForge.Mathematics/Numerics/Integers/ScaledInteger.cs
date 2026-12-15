using System.Numerics;
using MathForge.Numerics.Constants;

namespace MathForge.Numerics.Integers;

internal readonly record struct ScaledInteger(double Mantissa, long Exponent)
{
	private const int SignificantBits = 64;

	public static ScaledInteger Create(BigInteger value)
	{
		if (value.IsZero)
			return new ScaledInteger(0.0, 0);

		var absolute = BigInteger.Abs(value);
		var bits = absolute.GetBitLength();
		var shift = Math.Max(0L, bits - SignificantBits);
		var mantissa = (double)(absolute >> checked((int)shift));

		return new ScaledInteger(value.Sign < 0 ? -mantissa : mantissa, shift);
	}

	public double LogAbs() 
		=> Math.Log(Math.Abs(Mantissa)) + Exponent * Logs<double>.NaturalTwo;

	public double ToDouble()
	{
		if (Mantissa == 0.0)
			return 0.0;

		if (Exponent > int.MaxValue)
			return Math.CopySign(double.PositiveInfinity, Mantissa);

		return Math.ScaleB(Mantissa, (int)Exponent);
	}
}