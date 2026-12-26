using MathForge.SourceGenerators.Vectors.Entities;
using Microsoft.CodeAnalysis;

namespace MathForge.SourceGenerators.Vectors.Emitters;

internal sealed class VectorConversionEmitter
{
	public string EmitNamedGeneric(VectorModel named, VectorModel generic)
	{
		var namedType = named.Symbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
		var genericType = generic.Symbol.Construct(named.ScalarType).ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
		var coordinates = string.Join(", ", named.Coordinates.Select(coordinate => $"value.{coordinate.Name}"));

		return $"/// <summary>Copies the coordinates to the equivalent generic vector.</summary>\npublic static explicit operator {genericType}({namedType} value) => new({coordinates});\n\n" +
		       $"/// <summary>Copies the coordinates to the corresponding named vector.</summary>\npublic static explicit operator {namedType}({genericType} value) => new({coordinates});";
	}
	public string Emit(VectorModel source, VectorModel target)
	{
		if (source.Dimension == target.Dimension)
			throw new ArgumentException("Vector dimensions must differ.", nameof(target));

		if (source.IsGeneric != target.IsGeneric || (!source.IsGeneric && !SymbolEqualityComparer.Default.Equals(source.ScalarType, target.ScalarType)))
			throw new ArgumentException("Scalar types must match.", nameof(target));

		var sourceType = source.Symbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
		var targetType = (source.IsGeneric ? target.Symbol.Construct(source.ScalarType) : target.Symbol).ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);

		var arguments = string.Join(",\n        ", Enumerable.Range(0, target.Dimension).Select(i => i < source.Dimension
				                         ? $"value.{source.Coordinates[i].Name}"
				                         : source.IsGeneric ? $"{source.ScalarType.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)}.Zero" : $"default({source.ScalarType.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)})"));

		return $"/// <summary>Changes dimension by dropping trailing coordinates or padding with zeros.</summary>\npublic static explicit operator {targetType}({sourceType} value) => new({arguments});";
	}
}