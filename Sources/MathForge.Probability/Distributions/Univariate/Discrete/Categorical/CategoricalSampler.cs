using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Tables;
using MathForge.Random.Abstractions;
using MathForge.Sampling.Tables;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Discrete.Categorical;

/// <summary>Generates random samples from a category index drawn according to the supplied weights.</summary>
public sealed class CategoricalSampler<TReal> where TReal : IFloatingPointIeee754<TReal>
{
	private readonly Lazy<AliasTable<TReal>> _aliasTable;

	/// <summary>Initializes the categorical sampler.</summary>
	internal CategoricalSampler(CategoricalTable<TReal> table) => _aliasTable = new Lazy<AliasTable<TReal>>(() => new AliasTable<TReal>(table.Probabilities));

	#region Sampling

	/// <summary>Draws a sample using the supplied random source.</summary>
	internal int Sample(IRandom random) => _aliasTable.Value.Sample(random);

	/// <summary>Draws a sample using the supplied random source.</summary>
	public static int Sample(IRandom random, ReadOnlySpan<TReal> cumulativeProbabilities)
	{
		MathGuard.ThrowIfNull(random);

		MathGuard.ThrowIfEmpty(cumulativeProbabilities, nameof(cumulativeProbabilities), "Cumulative probabilities cannot be empty.");

		var value = random.NextFloatingPoint<TReal>();
		var low = 0;
		var high = cumulativeProbabilities.Length;

		while (low < high)
		{
			var middle = low + (high - low) / 2;

			if (NumericUtils.LessThan(value, cumulativeProbabilities[middle]))
				high = middle;
			else
				low = middle + 1;
		}

		MathGuard.ThrowIfEquals(low, cumulativeProbabilities.Length, MathGuardExceptionKind.InvalidOperation, null, "Invalid cumulative probability table.");

		return low;
	}

	#endregion
}
