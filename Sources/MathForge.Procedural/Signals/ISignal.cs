using System.Numerics;

namespace MathForge.Signals;

/// <summary>Defines the value of a signal as a function of its argument.</summary>
/// <typeparam name="T">Numeric representation of sampling coordinates and values.</typeparam>
public interface ISignal<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Evaluates the signal at the supplied time.</summary>
	public T Sample(T time);
}