using System.Numerics;

namespace MathForge.LinearAlgebra.Interfaces;

public interface IVector4<TSelf, T>
	where TSelf : struct, IVector4<TSelf, T>
	where T : INumber<T>
{
	public T X { get; }

	public T Y { get; }

	public T Z { get; }

	public T W { get; }

	public static abstract TSelf Create(T x, T y, T z, T w);
}