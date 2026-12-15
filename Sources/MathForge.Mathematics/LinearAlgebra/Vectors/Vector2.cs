using System.Numerics;
using MathForge.LinearAlgebra.Interfaces;

namespace MathForge.LinearAlgebra.Vectors;

public readonly record struct Vector2<T>(T X, T Y) : IVector2<Vector2<T>, T> where T : INumber<T>
{
	public static Vector2<T> Create(T x, T y) => new(x, y);
}
