using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Distributions.Univariate.Continuous.Normal;

public sealed partial class LogNormalFunctions<T> where T : IFloatingPointIeee754<T>
{
	#region Moments

	private UnivariateMoments<T> CalculateMoments()
	{
		return new UnivariateMoments<T>(
			T.Exp(_logMean),
			T.Exp(_logVariance),
			T.Exp(CalculateLogSkewness()),
			T.Exp(CalculateLogExcessKurtosis()));
	}

	private T CalculateLogSkewness()
		=> T.FusedMultiplyAdd(Fractions<T>.Half, _logRelativeVariance, LogMath.LogAddExp(_logRelativeVariance, Logs<T>.NaturalThree));

	private T CalculateLogExcessKurtosis()
	{
		// Excess kurtosis = 16v + 15v² + 6v³ + v⁴.

		var logV = _logRelativeVariance;
		var result = LogMath.LogAddExp(Constants.LogSixteen + logV, T.FusedMultiplyAdd(Numbers<T>.Two, logV, Constants.LogFifteen));

		result = LogMath.LogAddExp(result, T.FusedMultiplyAdd(Numbers<T>.Three, logV, Constants.LogSix));

		return LogMath.LogAddExp(result, Numbers<T>.Four * logV);
	}

	private T CalculateLogAttachmentFactor(int size)
	{
		// ((1 + v)^size - 1) / v
		// = expm1(size * sigma²) / expm1(sigma²).

		if (size == 1)
			return T.Zero;

		var n = T.CreateChecked(size);

		if (T.IsZero(_scaleSquared))
			return T.Log(n);

		var exponent = n * _scaleSquared;

		return LogMath.LogExpM1(exponent) - _logRelativeVariance;
	}

	private T CalculateLogRelativeVariance()
	{
		// Recover the logarithmic variance when sigma²
		// underflows to zero.

		if (T.IsZero(_scaleSquared))
			return Numbers<T>.Two * _logScale;

		return LogMath.LogExpM1(_scaleSquared);
	}

	#endregion

	#region Raw Moments

	/// <summary>Calculates a raw moment.</summary>
	[Pure]
	public T RawMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		return order switch
		{
			0 => T.One,
			1 => Mean,
			_ => T.Exp(CalculateLogRawMoment(order))
		};
	}

	/// <summary>Calculates a logarithmic raw moment.</summary>
	[Pure]
	public T LogRawMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		return order switch
		{
			0 => T.Zero,
			1 => _logMean,
			_ => CalculateLogRawMoment(order)
		};
	}

	private T CalculateLogRawMoment(int order)
	{
		if (order == 0)
			return T.Zero;

		// E[X^r] = exp(r * mu + r² * sigma² / 2).

		var n = T.CreateChecked(order);
		var half = Fractions<T>.Half;

		var halfOrderScale = (half * n) * Scale;

		if (T.IsPositiveInfinity(halfOrderScale * Scale))
		{
			var halfInner = T.FusedMultiplyAdd(Fractions<T>.Quarter * n * Scale, Scale, half * Location);
			return (n * halfInner) * Numbers<T>.Two;
		}

		var inner = T.FusedMultiplyAdd(halfOrderScale, Scale, Location);
		return n * inner;
	}

	#endregion

	#region Central Moments

	/// <summary>Calculates a central moment.</summary>
	[Pure]
	public T CentralMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		return order switch
		{
			0 => T.One,
			1 => T.Zero,
			2 => Variance,
			_ => T.Exp(LogCentralMoment(order))
		};
	}

	/// <summary>Calculates a logarithmic central moment.</summary>
	[Pure]
	public T LogCentralMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		return order switch
		{
			0 => T.Zero,
			1 => T.NegativeInfinity,
			2 => _logVariance,
			_ => MomentMath.ScaleLogMoment(LogStandardizedMoment(order), _logStandardDeviation, order)
		};
	}

	#endregion

	#region Standardized Moments

	/// <summary>Calculates a standardized moment.</summary>
	[Pure]
	public T StandardizedMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		return order switch
		{
			0 or 2 => T.One,
			1 => T.Zero,
			3 => Skewness,
			4 => Kurtosis,
			_ => T.Exp(LogStandardizedMoment(order))
		};
	}

	/// <summary>Calculates a logarithmic standardized moment.</summary>
	[Pure]
	public T LogStandardizedMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		switch (order)
		{
			case 0:
			case 2: return T.Zero;
			case 1: return T.NegativeInfinity;
			case 3: return CalculateLogSkewness();
			case 4: return LogMath.LogAddExp(Logs<T>.NaturalThree, CalculateLogExcessKurtosis());
		}

		var cumulants = CalculateLogStandardizedCumulants(order);

		return MomentMath.LogCentralMomentFromLogCumulants<T>(cumulants, order);
	}

	#endregion

	#region Cumulants

	/// <summary>Calculates a cumulant.</summary>
	[Pure]
	public T Cumulant(int order)
	{
		MathArgumentException.ThrowIfNegativeOrZero(order);

		return order switch
		{
			1 => Mean,
			2 => Variance,
			_ => T.Exp(LogCumulant(order))
		};
	}

	/// <summary>Calculates a logarithmic cumulant.</summary>
	[Pure]
	public T LogCumulant(int order)
	{
		MathArgumentException.ThrowIfNegativeOrZero(order);

		return order switch
		{
			1 => _logMean,
			2 => _logVariance,
			_ => MomentMath.ScaleLogMoment(LogStandardizedCumulant(order), _logStandardDeviation, order)
		};
	}

	/// <summary>Calculates a standardized cumulant.</summary>
	[Pure]
	public T StandardizedCumulant(int order)
	{
		MathArgumentException.ThrowIfNegativeOrZero(order);

		return order switch
		{
			1 => T.Zero,
			2 => T.One,
			3 => Skewness,
			4 => ExcessKurtosis,
			_ => T.Exp(LogStandardizedCumulant(order))
		};
	}

	/// <summary>Calculates a logarithmic standardized cumulant.</summary>
	[Pure]
	public T LogStandardizedCumulant(int order)
	{
		MathArgumentException.ThrowIfNegativeOrZero(order);

		return order switch
		{
			1 => T.NegativeInfinity,
			2 => T.Zero,
			3 => CalculateLogSkewness(),
			4 => CalculateLogExcessKurtosis(),
			_ => CalculateLogStandardizedCumulants(order)[order]
		};
	}

	/// <summary>
	/// Calculates logarithmic standardized cumulants
	/// using connected weighted graphs.
	/// </summary>
	/// <remarks>
	/// The algorithm requires O(n²) time and O(n) auxiliary memory.
	/// </remarks>
	private T[] CalculateLogStandardizedCumulants(int order)
	{
		var length = checked(order + 1);
		var cumulants = new T[length];

		Array.Fill(cumulants, T.NegativeInfinity);

		if (order < 2)
			return cumulants;

		cumulants[2] = T.Zero;

		if (order < 3)
			return cumulants;

		cumulants[3] = CalculateLogSkewness();

		if (order < 4)
			return cumulants;

		cumulants[4] = CalculateLogExcessKurtosis();

		if (order == 4)
			return cumulants;

		if (T.IsPositiveInfinity(_scaleSquared))
		{
			Array.Fill(cumulants, T.PositiveInfinity, 5, order - 4);
			return cumulants;
		}

		// partitions[m] corresponds to the normalized
		// connected graph polynomial of order m + 1.

		var partitions = new T[order];
		var attachments = new T[order];

		partitions[0] = T.Zero;

		for (var k = 1; k < order; k++)
			attachments[k] = CalculateLogAttachmentFactor(k);

		for (var m = 1; m < order; m++)
		{
			var result = T.NegativeInfinity;
			var logCoefficient = T.Zero;

			for (var k = 1; k <= m; k++)
			{
				var term = logCoefficient + partitions[k - 1] + attachments[k] + partitions[m - k];

				result = LogMath.LogAddExp(result, term);

				if (k < m)
					logCoefficient += LogMath.LogRatio(T.CreateChecked(m - k), T.CreateChecked(k));
			}

			partitions[m] = result;

			var n = m + 1;

			if (n < 5)
				continue;

			var exponent = T.FusedMultiplyAdd(Fractions<T>.Half, T.CreateChecked(n), -T.One);

			cumulants[n] = T.FusedMultiplyAdd(exponent, _logRelativeVariance, result);
		}

		return cumulants;
	}

	#endregion
}
