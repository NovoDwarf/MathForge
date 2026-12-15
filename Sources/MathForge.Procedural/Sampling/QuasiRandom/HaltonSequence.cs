using System.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Sampling.QuasiRandom;

public sealed class HaltonSequence<T> : ISequence<T> where T : IFloatingPointIeee754<T>
{

	private readonly T _inverseBase;

	public HaltonSequence(uint @base = 2)
	{
		MathArgumentException.ThrowIfLessThan(@base, 2u);

		Base = @base;
        
		_inverseBase = T.One / T.CreateChecked(@base);
	}

	public uint Base { get; }
	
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