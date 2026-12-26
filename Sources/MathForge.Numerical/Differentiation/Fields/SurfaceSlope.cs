namespace MathForge.Numerical.Differentiation.Fields;

/// <summary>Estimates the local slope of a sampled height field.</summary>
public static class SurfaceSlope
{
	/// <summary>Estimates the local surface properties from the surrounding height samples.</summary>
	public static float Sample(ReadOnlySpan<float> upper, ReadOnlySpan<float> center, ReadOnlySpan<float> lower, int x, float inverseDy)
	{
		var left = Math.Max(0, x - 1);
		var right = Math.Min(center.Length - 1, x + 1);

		var dx = left == right
			? 0f
			: (center[right] - center[left]) / (right - left);

		var dy = (lower[x] - upper[x]) * inverseDy;

		return MathF.Sqrt(dx * dx + dy * dy);
	}
}