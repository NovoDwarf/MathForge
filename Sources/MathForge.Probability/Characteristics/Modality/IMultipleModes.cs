using MathForge.Characteristics.Modality.Sets;

namespace MathForge.Characteristics.Modality;

public interface IMultipleModes<T> : IModalDistribution<T>
{
	public IReadOnlyList<T> Modes { get; }

	IModalSet<T> IModalDistribution<T>.ModalSet => new FiniteModalSet<T>(Modes);
}