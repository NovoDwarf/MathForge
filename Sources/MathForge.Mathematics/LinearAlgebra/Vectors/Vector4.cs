using System.Numerics;
using MathForge.Attributes;

namespace MathForge.LinearAlgebra.Vectors;

[Vector(4)]
public readonly partial record struct Vector4<T>(T X, T Y, T Z, T W) : IVector4<Vector4<T>, T> 
	where T : INumber<T>;