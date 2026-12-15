using System.Numerics;

namespace MathForge.Noises.Abstractions.Vector;

public interface IVectorNoise<T> where T : IFloatingPointIeee754<T>;

public interface IVectorNoise2D<T> : IVectorNoise<T>
	where T : IFloatingPointIeee754<T>
{
	public (T X, T Y) Sample(T x, T y);
}

public interface IVectorNoise3D<T> : IVectorNoise<T>
	where T : IFloatingPointIeee754<T>
{
	public (T X, T Y, T Z) Sample(T x, T y, T z);
}