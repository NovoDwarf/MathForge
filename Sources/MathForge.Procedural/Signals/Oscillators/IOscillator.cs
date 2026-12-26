using System.Numerics;

namespace MathForge.Signals.Oscillators;

/// <summary>Describes a periodic signal by frequency and period.</summary>
/// <typeparam name="T">Numeric representation of sampling coordinates and values.</typeparam>
public interface IOscillator<T> : ISignal<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Gets the number of cycles per unit of time.</summary>
	public T Frequency { get; }

	/// <summary>Gets the time required for one complete cycle.</summary>
	public T Period { get; }
}