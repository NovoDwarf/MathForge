using System.Numerics;
using MathForge.Attributes;

namespace MathForge.LinearAlgebra.Vectors;

/// <summary>A 2-dimensional vector with components of the same numeric type.</summary>
/// <typeparam name="T">The scalar type implementing generic math.</typeparam>
/// <param name="X">The X coordinate.</param>
/// <param name="Y">The Y coordinate.</param>
/// <remarks>
/// Arithmetic and squared lengths use T's native operators. Select a wider accumulator
/// for dot products or an IEEE floating-point result type for lengths and normalization.
/// Explicit conversions select another scalar type or vector dimension.
/// </remarks>
[Vector(2)]
public readonly partial record struct Vector2<T>(T X, T Y) : IVector2<Vector2<T>, T>
	where T : INumber<T>;
