namespace MathForge.Numerical.Combinatorics.Internals;

/// <summary>Computes factorials by successive multiplication.</summary>
public class FactorialIterative
{
	/// <summary>Computes factorials by successive multiplication.</summary>
	public static double Calculate(int n)
	{
		var result = 1.0;

		for (var i = 2; i <= n; i++)
			result *= i;

		return result;
	}
}