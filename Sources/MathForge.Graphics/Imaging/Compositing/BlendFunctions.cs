using MathForge.Numerics;

namespace MathForge.Graphics.Imaging.Compositing;

public static class BlendFunctions
{
	public static float Average(float a, float b)
		=> (a + b) * 0.5f;

	public static float Add(float a, float b)
		=> a + b;

	public static float Subtract(float a, float b)
		=> a - b;

	public static float Multiply(float a, float b)
		=> a * b;

	public static float Divide(float a, float b)
		=> NumericUtils.AreEqual(b, 0f) ? 1f : a / b;

	public static float Screen(float a, float b)
		=> 1f - (1f - a) * (1f - b);

	public static float Overlay(float a, float b)
		=> NumericUtils.LessThan(a, 0.5f) ? 2f * a * b : 1f - 2f * (1f - a) * (1f - b);

	public static float Max(float a, float b)
		=> MathF.Max(a, b);

	public static float Min(float a, float b)
		=> MathF.Min(a, b);

	public static float Power(float a, float b)
		=> MathF.Pow(MathF.Max(a, 0.0001f), Math.Clamp(b, 0.0001f, 8f));

	public static float Root(float a, float b)
		=> MathF.Pow(MathF.Max(a, 0.0001f), 1f / Math.Clamp(b, 0.0001f, 8f));

	public static float Difference(float a, float b)
		=> MathF.Abs(a - b);

	public static float DetailWithDifferences(float a, float b)
		=> a + (a - b);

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

	public static float BlendWithStrength(float original, float combined, float strength)
		=> Math.Clamp(float.Lerp(original, combined, strength), 0f, 1f);
}