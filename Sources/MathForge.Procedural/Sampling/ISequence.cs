namespace MathForge.Sampling;

public interface ISequence<T>
{
	public T Sample(ulong index);
}