namespace MathForge.Numerics.Transforms;

public static class RangeSelection
{
	public static float Evaluate(float value, float min, float max, float falloff)
	{
		if (NumericUtils.LessThanOrEqual(falloff, 0f))
			return NumericUtils.GreaterThanOrEqual(value, min) && NumericUtils.LessThanOrEqual(value, max) ? 1f : 0f;
		
		var enter = SmoothStep(1d + ((double)value - min) / falloff);
		var exit = SmoothStep(1d + ((double)max - value) / falloff);

		return (float)(enter * exit);
	}

	private static double SmoothStep(double value)
	{
		var t = Math.Clamp(value, 0d, 1d);
		return t * t * (3d - 2d * t);
	}
}
