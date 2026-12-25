using System.Numerics;
using MathForge.Attributes;

namespace MathForge.LinearAlgebra.Vectors;

[Vector(3)]
public readonly partial record struct Vector3<T>(T X, T Y, T Z) : IVector3<Vector3<T>, T>
	where T : INumber<T>;