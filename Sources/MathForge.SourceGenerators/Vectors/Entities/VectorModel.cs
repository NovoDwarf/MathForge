using System.Collections.Immutable;
using Microsoft.CodeAnalysis;

namespace MathForge.SourceGenerators.Vectors.Entities;

internal sealed record VectorModel(
	INamedTypeSymbol Symbol,
	int Dimension,
	ITypeSymbol ScalarType,
	ImmutableArray<IPropertySymbol> Coordinates)
{
	public INamedTypeSymbol Symbol { get; } = Symbol;
	public int Dimension { get; } = Dimension;
	public bool IsGeneric => Symbol.Arity == 1;
	public ITypeSymbol ScalarType { get; } = ScalarType;
	public ImmutableArray<IPropertySymbol> Coordinates { get; } = Coordinates;
}