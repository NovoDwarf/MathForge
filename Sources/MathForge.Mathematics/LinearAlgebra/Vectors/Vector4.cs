using System.Numerics;
using MathForge.Attributes;

namespace MathForge.LinearAlgebra.Vectors;

/// <summary>A 4-dimensional vector with components of the same numeric type.</summary>
/// <typeparam name="T">The scalar type implementing generic math.</typeparam>
/// <param name="X">The X coordinate.</param>
/// <param name="Y">The Y coordinate.</param>
/// <param name="Z">The Z coordinate.</param>
/// <param name="W">The W coordinate.</param>
/// <remarks>
/// Arithmetic and squared lengths use T's native operators. Select a wider accumulator
/// for dot products or an IEEE floating-point result type for lengths and normalization.
/// Explicit conversions select another scalar type or vector dimension.
/// </remarks>
[Vector(4)]
public readonly partial record struct Vector4<T>(T X, T Y, T Z, T W) : IVector4<Vector4<T>, T> 
	where T : INumber<T>;
