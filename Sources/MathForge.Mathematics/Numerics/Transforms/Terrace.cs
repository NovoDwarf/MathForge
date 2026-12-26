namespace MathForge.Numerics.Transforms;

/// <summary>Maps values to discrete levels with controllable transitions.</summary>
public static class Terrace
{
	/// <summary>Quantizes the value into levels and smooths transitions between adjacent levels.</summary>
	public static float Evaluate(float value, int steps, float smoothness)
	{
		value = Math.Clamp(value, 0f, 1f);
		steps = Math.Max(1, steps);
		smoothness = Math.Clamp(smoothness, 0f, 1f);

		if (NumericUtils.GreaterThanOrEqual(smoothness, 1f))
			return value;

		var scaled = value * steps;
		var level = MathF.Floor(scaled);

		if (NumericUtils.LessThanOrEqual(smoothness, 0f))
			return level / steps;

		var fraction = scaled - level;
		var transition = Math.Clamp((fraction - (1f - smoothness)) / smoothness, 0f, 1f);

		return (level + transition) / steps;
	}
}