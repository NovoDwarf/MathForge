using System.Numerics;
using MathForge.Attributes;

namespace MathForge.LinearAlgebra.Vectors;

[Vector(2)]
public readonly partial record struct Vector2<T>(T X, T Y) : IVector2<Vector2<T>, T>
	where T : INumber<T>;