using MathForge.Characteristics.Modality.Sets;

namespace MathForge.Characteristics.Modality;

/// <summary>Identifies values tied for maximum probability mass or density.</summary>
/// <typeparam name="T">Numeric type used to represent the distribution values.</typeparam>
public interface IMultipleModes<T> : IModalDistribution<T>
{
	/// <summary>Gets the locations sharing the maximum density or mass.</summary>
	public IReadOnlyList<T> Modes { get; }

	IModalSet<T> IModalDistribution<T>.ModalSet => new FiniteModalSet<T>(Modes);
}