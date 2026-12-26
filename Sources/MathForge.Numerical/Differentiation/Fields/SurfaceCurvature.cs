using MathForge.Numerics;

using MathForge.Numerics.Comparers;
namespace MathForge.Numerical.Differentiation.Fields;

public static class SurfaceCurvature
{
	private const float GradientEpsilonSquared = FloatingPointComparer.SingleAbsoluteTolerance * FloatingPointComparer.SingleAbsoluteTolerance;

	public static float Compute(SurfaceDerivatives derivatives, ConvexityType type)
	{
		return type switch
		{
			ConvexityType.Total => Total(derivatives),
			ConvexityType.Plan => Plan(derivatives),
			ConvexityType.Profile => Profile(derivatives),
			ConvexityType.Tangent => Tangential(derivatives),

			_ => throw new ArgumentOutOfRangeException(nameof(type))
		};
	}

	public static float Total(SurfaceDerivatives derivatives)
	{
		var (p, q, r, t, s) = derivatives;

		var gradientSquared = derivatives.GradientSquared;
		var metric = 1f + gradientSquared;

		var numerator = (1f + q * q) * r - 2f * p * q * s + (1f + p * p) * t;

		return -numerator / (2f * metric * MathF.Sqrt(metric));
	}

	public static float Plan(SurfaceDerivatives derivatives)
	{
		var gradientSquared = derivatives.GradientSquared;

		if (FloatingPointComparer.IsNearlyZero(gradientSquared, GradientEpsilonSquared))
			return 0f;

		return -CrossGradientNumerator(derivatives) / (gradientSquared * MathF.Sqrt(gradientSquared));
	}

	public static float Profile(SurfaceDerivatives derivatives)
	{
		var (p, q, r, t, s) = derivatives;

		var gradientSquared = derivatives.GradientSquared;

		if (FloatingPointComparer.IsNearlyZero(gradientSquared, GradientEpsilonSquared))
			return 0f;

		var metric = 1f + gradientSquared;
		var numerator = p * p * r + 2f * p * q * s + q * q * t;

		return -numerator / (gradientSquared * metric * MathF.Sqrt(metric));
	}

	public static float Tangential(SurfaceDerivatives derivatives)
	{
		var gradientSquared = derivatives.GradientSquared;

		if (FloatingPointComparer.IsNearlyZero(gradientSquared, GradientEpsilonSquared))
			return 0f;

		return -CrossGradientNumerator(derivatives) / (gradientSquared * MathF.Sqrt(1f + gradientSquared));
	}

	private static float CrossGradientNumerator(SurfaceDerivatives derivatives)
	{
		var (p, q, r, t, s) = derivatives;

		return q * q * r - 2f * p * q * s + p * p * t;
	}
}