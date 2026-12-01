using System.Numerics;

namespace MathForge.Noises.Abstractions;

public interface INoise<T> :
	INoise1D<T>,
	INoise2D<T>,
	INoise3D<T>
	where T : IFloatingPointIeee754<T>;