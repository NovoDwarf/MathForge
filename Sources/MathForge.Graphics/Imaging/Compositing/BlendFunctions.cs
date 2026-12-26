using MathForge.Numerics;

namespace MathForge.Graphics.Imaging.Compositing;

/// <summary>Combines two scalar channel values using the chosen blend rule.</summary>
public static class BlendFunctions
{
	/// <summary>Computes the arithmetic mean of the two channels.</summary>
	public static float Average(float a, float b)
		=> (a + b) * 0.5f;

	/// <summary>Adds both channel intensities.</summary>
	public static float Add(float a, float b)
		=> a + b;

	/// <summary>Subtracts the second intensity from the first.</summary>
	public static float Subtract(float a, float b)
		=> a - b;

	/// <summary>Multiplies the channel intensities.</summary>
	public static float Multiply(float a, float b)
		=> a * b;

	/// <summary>Divides the first channel by the second and returns one for a zero divisor.</summary>
	public static float Divide(float a, float b)
		=> NumericUtils.AreEqual(b, 0f) ? 1f : a / b;

	/// <summary>Multiplies the complemented channels and complements the result.</summary>
	public static float Screen(float a, float b)
		=> 1f - (1f - a) * (1f - b);

	/// <summary>Uses multiplication below a base value of one half and a screen-style curve above it.</summary>
	public static float Overlay(float a, float b)
		=> NumericUtils.LessThan(a, 0.5f) ? 2f * a * b : 1f - 2f * (1f - a) * (1f - b);

	/// <summary>Selects the brighter of the two channel values.</summary>
	public static float Max(float a, float b)
		=> MathF.Max(a, b);

	/// <summary>Selects the darker of the two channel values.</summary>
	public static float Min(float a, float b)
		=> MathF.Min(a, b);

	/// <summary>Gets the exponent used to shape the noise amplitude.</summary>
	public static float Power(float a, float b)
		=> MathF.Pow(MathF.Max(a, 0.0001f), Math.Clamp(b, 0.0001f, 8f));

	/// <summary>Raises the positive-clamped base to the reciprocal of a bounded degree.</summary>
	public static float Root(float a, float b)
		=> MathF.Pow(MathF.Max(a, 0.0001f), 1f / Math.Clamp(b, 0.0001f, 8f));

	/// <summary>Returns the absolute difference between the two channels.</summary>
	public static float Difference(float a, float b)
		=> MathF.Abs(a - b);

	/// <summary>Adds the signed difference to the first channel to accentuate detail.</summary>
	public static float DetailWithDifferences(float a, float b)
		=> a + (a - b);

	/// <summary>Applies the selected blend function to a pair of scalar channel values.</summary>
	public static float Combine(float a, float b, BlendMethod method)
		=> method switch
		{
			BlendMethod.Average => Average(a, b),
			BlendMethod.Add => Add(a, b),
			BlendMethod.Subtract => Subtract(a, b),
			BlendMethod.Multiply => Multiply(a, b),
			BlendMethod.Divide => Divide(a, b),
			BlendMethod.Screen => Screen(a, b),
			BlendMethod.Overlay => Overlay(a, b),
			BlendMethod.Max => Max(a, b),
			BlendMethod.Min => Min(a, b),
			BlendMethod.Power => Power(a, b),
			BlendMethod.Root => Root(a, b),
			BlendMethod.ExtractDifferences => Subtract(a, b),
			BlendMethod.DetailWithDifferences => DetailWithDifferences(a, b),
			BlendMethod.AbsoluteDifferences => Difference(a, b),

			_ => throw new ArgumentOutOfRangeException(nameof(method))
		};

	/// <summary>Interpolates between the original channel and the blended result using the supplied strength.</summary>
	public static float BlendWithStrength(float original, float combined, float strength)
		=> Math.Clamp(float.Lerp(original, combined, strength), 0f, 1f);
}