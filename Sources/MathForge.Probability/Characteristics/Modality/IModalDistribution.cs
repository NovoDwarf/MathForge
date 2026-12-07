namespace MathForge.Characteristics.Modality;

public interface IModalDistribution<T>
{
	IModalSet<T> ModalSet { get; }
}