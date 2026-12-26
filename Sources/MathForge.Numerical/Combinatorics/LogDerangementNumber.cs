using System.Numerics;
using MathForge.Numerical.SpecialFunctions.Gamma;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Numerical.Combinatorics;

/// <summary>Evaluates the logarithm of the number of permutations without fixed points.</summary>
public static class LogDerangementNumber
{
	/// <summary>Evaluates the logarithm of the number of permutations without fixed points.</summary>
	/// <typeparam name="T">Numeric representation used for the calculation.</typeparam>
	public static T Calculate<T>(int n) where T : IFloatingPointIeee754<T>
		=> T.CreateSaturating(Calculate(n));

	/// <summary>Evaluates the logarithm of the number of permutations without fixed points.</summary>
	public static double Calculate(int n)
	{
		MathGuard.ThrowIfNegative(n);

		switch (n)
		{
			case 0: return 0.0;
			case 1: return double.NegativeInfinity;
			case >= 20: return LogGammaFunction.Calculate(n + 1.0) - 1.0;
		}

		var previous = double.NegativeInfinity;
		var current = 0.0;

		for (var i = 3; i <= n; i++)
		{
			var next = Math.Log(i - 1.0) + LogMath.LogAddExp(current, previous);

			previous = current;
			current = next;
		}

		return current;
	}
}