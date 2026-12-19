namespace MathForge.Characteristics.Modality.Sets;

public sealed class EmptyModalSet<T> : IModalSet<T>
{
	public static EmptyModalSet<T> Instance { get; } = new();

	private EmptyModalSet() { }

	public bool Contains(T value)
	{
		return false;
	}
}