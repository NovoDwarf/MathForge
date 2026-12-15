namespace MathForge.Numerical.Differentiation.Fields;

public readonly record struct SurfaceDerivatives(float Dx, float Dy, float Dxx, float Dyy, float Dxy)
{
	public float GradientSquared => Dx * Dx + Dy * Dy;

	public float GradientMagnitude => MathF.Sqrt(GradientSquared);

	public float Laplacian => Dxx + Dyy;

	public static SurfaceDerivatives Sample(ReadOnlySpan<float> upper, ReadOnlySpan<float> center, ReadOnlySpan<float> lower, int x)
	{
		var left = Math.Max(0, x - 1);
		var right = Math.Min(center.Length - 1, x + 1);

		var c = center[x];

		var l = center[left];
		var r = center[right];

		var u = upper[x];
		var d = lower[x];

		var ul = upper[left];
		var ur = upper[right];

		var dl = lower[left];
		var dr = lower[right];

		var dx = (r - l) * 0.5f;
		var dy = (d - u) * 0.5f;

		var dxx = r - 2f * c + l;
		var dyy = d - 2f * c + u;

		var dxy = (dr - dl - ur + ul) * 0.25f;

		return new SurfaceDerivatives(dx, dy, dxx, dyy, dxy);
	}
}