using System.Numerics;
using MathForge.Numerical.SpecialFunctions.Gamma;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Continuous.Uniform;

/// <summary>Computes cumulants for the uniform distribution.</summary>
public static class UniformCumulants<T> where T : IFloatingPointIeee754<T>
{
	private static readonly T LogTwoPi = Maths<T>.LnTau;

	#region Calculations

	/// <summary>Evaluates the cumulant of the requested order.</summary>
	[Pure]
	public static T Calculate(int order)
		=> CalculateScaled(order, T.Zero);

	/// <summary>Computes the cumulant after scaling the uniform variable.</summary>
	[Pure]
	internal static T CalculateScaled(int order, T logScale)
	{
		MathGuard.ThrowIfNegativeOrZero(order);

		if (order == 1)
			return Fractions<T>.Half * T.Exp(logScale);

		if ((order & 1) != 0)
			return T.Zero;

		var exact = order switch
		{
			2 => T.One / Numbers<T>.Twelve,
			4 => -T.One / T.CreateChecked(120),
			6 => T.One / T.CreateChecked(252),
			8 => -T.One / T.CreateChecked(240),
			10 => T.One / T.CreateChecked(132),
			_ => T.NaN
		};

		if (!T.IsNaN(exact))
			return exact * T.Exp(logScale);

		var logMagnitude =
			Logs<T>.NaturalTwo
			+ LogGammaFunction.Calculate(T.CreateChecked(order))
			+ T.Log(EvaluateZeta(order))
			- T.CreateChecked(order) * LogTwoPi
			+ logScale;

		var magnitude = T.Exp(logMagnitude);

		return (order & 3) == 0
			? -magnitude
			: magnitude;
	}

	#endregion

	private static T EvaluateZeta(int order)
	{
		var result = T.One;

		for (var k = 2; ; k++)
		{
			var term = T.Pow(T.CreateChecked(k), -T.CreateChecked(order));
			var next = result + term;

			if (NumericUtils.AreEqual(next, result))
				return result;

			result = next;
		}
	}
}
