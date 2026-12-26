using System.Numerics;
using MathForge.Geometry.Primitives;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerical.Interpolation.Polynomial;

/// <summary>Evaluates the polynomial through the samples using Lagrange basis functions.</summary>
public static class LagrangeInterpolation
{
	/// <summary>Evaluates the polynomial through the samples using Lagrange basis functions.</summary>
	/// <typeparam name="T">Numeric representation used for the calculation.</typeparam>
	[Pure]
	public static T Interpolate<T>(ReadOnlySpan<Point2<T>> points, T x) where T : INumber<T>
	{
		MathGuard.ThrowIfZero(points.Length, nameof(points));
		
		var result = T.Zero;

		for (var i = 0; i < points.Length; i++)
		{
			var basis = T.One;

			for (var j = 0; j < points.Length; j++)
			{
				if (i == j)
					continue;

				basis *= (x - points[j].X) / (points[i].X - points[j].X);
			}

			result += points[i].Y * basis;
		}

		return result;
	}
}