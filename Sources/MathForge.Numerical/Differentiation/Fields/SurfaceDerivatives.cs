namespace MathForge.Numerical.Differentiation.Fields;

/// <summary>Stores first and second derivatives of a scalar surface on a two-dimensional grid.</summary>
/// <param name="Dx">First partial derivative along X.</param>
/// <param name="Dy">First partial derivative along Y.</param>
/// <param name="Dxx">Second partial derivative along X.</param>
/// <param name="Dyy">Second partial derivative along Y.</param>
/// <param name="Dxy">Mixed second derivative with respect to X and Y.</param>
public readonly record struct SurfaceDerivatives(float Dx, float Dy, float Dxx, float Dyy, float Dxy)
{
	/// <summary>Gets the sum of the squares of the two first derivatives.</summary>
	public float GradientSquared => Dx * Dx + Dy * Dy;

	/// <summary>Gets the Euclidean length of the surface gradient.</summary>
	public float GradientMagnitude => MathF.Sqrt(GradientSquared);

	/// <summary>Gets the sum of the second derivatives along the coordinate axes.</summary>
	public float Laplacian => Dxx + Dyy;

	/// <summary>Estimates the local surface properties from the surrounding height samples.</summary>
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