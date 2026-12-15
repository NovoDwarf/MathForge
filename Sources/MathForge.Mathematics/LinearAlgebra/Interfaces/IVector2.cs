using System.Numerics;

namespace MathForge.LinearAlgebra.Interfaces;

public interface IVector2<TSelf, T>
	where TSelf : struct, IVector2<TSelf, T>
	where T : INumber<T>
{
	public T X { get; }

	public T Y { get; }

	public static abstract TSelf Create(T x, T y);
}