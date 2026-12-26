using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Summation;

namespace MathForge.Numerical.Series.Transformations;

/// <summary>Accelerates convergence of an alternating series using successive differences.</summary>
public static class EulerSeriesTransformation
{
	/// <summary>Accelerates convergence of an alternating series using successive differences.</summary>
	/// <typeparam name="T">Numeric representation used for the calculation.</typeparam>
	public static T Calculate<T>(ReadOnlySpan<T> terms) where T : IFloatingPointIeee754<T>
	{
		if (terms.IsEmpty)
			return T.Zero;

		var differences = terms.ToArray();

		return CalculateInPlace(differences);
	}

	/// <summary>Evaluates the Euler transform, reusing the supplied terms as working storage.</summary>
	/// <typeparam name="T">Numeric representation used for the calculation.</typeparam>
	public static T CalculateInPlace<T>(Span<T> differences) where T : IFloatingPointIeee754<T>
	{
		var sum = new CompensatedSum<T>();
		var half = Fractions<T>.Half;
		var weight = half;

		for (var n = 0; n < differences.Length; n++)
		{
			sum.Add(differences[0] * weight);

			var count = differences.Length - n - 1;

			for (var k = 0; k < count; k++) 
				differences[k] -= differences[k + 1];

			weight *= half;

			if (NumericUtils.AreEqual(weight, T.Zero))
				break;
		}

		return sum.Value;
	}
}