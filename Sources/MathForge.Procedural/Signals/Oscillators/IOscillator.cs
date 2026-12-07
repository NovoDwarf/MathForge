using System.Numerics;

namespace MathForge.Signals.Oscillators;

public interface IOscillator<T> : ISignal<T> where T : IFloatingPointIeee754<T>
{
	public T Frequency { get; }

	public T Period { get; }
}