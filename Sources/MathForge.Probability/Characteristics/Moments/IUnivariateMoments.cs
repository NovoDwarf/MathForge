using System.Numerics;

namespace MathForge.Characteristics.Moments;

public interface IUnivariateMoments<T> where T : IFloatingPointIeee754<T>
{
	public T Mean { get; }

	public T Variance { get; }

	public T StandardDeviation => T.Sqrt(Variance);

	public T Skewness { get; }

	public T ExcessKurtosis { get; }
}