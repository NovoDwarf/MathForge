using System.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Sampling.QuasiRandom;

/// <summary>Generates low-discrepancy samples by reversing digits in a chosen base.</summary>
/// <typeparam name="T">Numeric representation of sampling coordinates and values.</typeparam>
public sealed class HaltonSequence<T> : ISequence<T> where T : IFloatingPointIeee754<T>
{

	private readonly T _inverseBase;

	/// <summary>Sets the radix used to reverse index digits.</summary>
	public HaltonSequence(uint @base = 2)
	{
		MathGuard.ThrowIfLessThan(@base, 2u);

		Base = @base;
        
		_inverseBase = T.One / T.CreateChecked(@base);
	}

	/// <summary>Gets the radix used to reverse the digits of the sample index.</summary>
	public uint Base { get; }
	
	/// <summary>Returns the sequence element at the supplied index.</summary>
	public T Sample(ulong index)
	{
		var result = T.Zero;
		var factor = _inverseBase;

		while (index > 0)
		{
			var digit = index % Base;

			result += T.CreateChecked(digit) * factor;

			index /= Base;
			factor *= _inverseBase;
		}

		return result;
	}
}