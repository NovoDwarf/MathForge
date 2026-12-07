using MathForge.Characteristics.Modality.Sets;

namespace MathForge.Characteristics.Modality;

public interface IMode<T> : IModalDistribution<T>
{
	public T Mode { get; }

	IModalSet<T> IModalDistribution<T>.ModalSet => new SingletonModalSet<T>(Mode);
}