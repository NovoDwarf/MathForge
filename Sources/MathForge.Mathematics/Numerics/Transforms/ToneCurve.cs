namespace MathForge.Numerics.Transforms;

/// <summary>Adjusts contrast around a midpoint and remaps the black and white levels.</summary>
public static class ToneCurve
{
	/// <summary>Remaps the input using the midpoint, contrast and black and white levels.</summary>
	public static float Evaluate(float value, float midpoint, float contrast, float black, float white)
	{
		value = Math.Clamp(value, 0f, 1f);
		midpoint = Math.Clamp(midpoint, 0.01f, 0.99f);
		contrast = MathF.Max(0.05f, contrast);
		black = Math.Clamp(black, 0f, 1f);
		white = Math.Clamp(white, 0f, 1f);

		if (NumericUtils.AreEqual(black, white))
			return black;

		if (NumericUtils.AreEqual(midpoint, 0.5f) && NumericUtils.AreEqual(contrast, 1f))
			return float.Lerp(black, white, value);

		var transformed = NumericUtils.LessThan(value, midpoint)
			? 0.5f * MathF.Pow(value / midpoint, contrast)
			: 1f - 0.5f * MathF.Pow((1f - value) / (1f - midpoint), contrast);

		return Math.Clamp(float.Lerp(black, white, transformed), 0f, 1f);
	}
}