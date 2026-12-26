using MathForge.Characteristics.Modality.Sets;

namespace MathForge.Characteristics.Modality;

/// <summary>Identifies a value that maximizes probability mass or density.</summary>
/// <typeparam name="T">Numeric type used to represent the distribution values.</typeparam>
public interface IMode<T> : IModalDistribution<T>
{
	/// <summary>Gets a location of maximum density or probability mass.</summary>
	public T Mode { get; }

	IModalSet<T> IModalDistribution<T>.ModalSet => new SingletonModalSet<T>(Mode);
}