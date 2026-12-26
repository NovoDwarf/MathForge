namespace MathForge.Characteristics.Modality;

/// <summary>Exposes all outcomes that maximize the probability mass or density.</summary>
/// <typeparam name="T">Numeric type used to represent the distribution values.</typeparam>
public interface IModalDistribution<T>
{
	/// <summary>Gets the outcomes attaining the maximum density or probability mass.</summary>
	public IModalSet<T> ModalSet { get; }
}