namespace MathForge.Sampling;

/// <summary>Maps a sequence index to a deterministic sample.</summary>
/// <typeparam name="T">Numeric representation of sampling coordinates and values.</typeparam>
public interface ISequence<T>
{
	/// <summary>Returns the sequence element at the supplied index.</summary>
	public T Sample(ulong index);
}