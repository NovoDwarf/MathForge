using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace MathForge.Analyzers.Semantics;

/// <summary>Uses the semantic model to assess whether a guard can evaluate an expression safely.</summary>
public class MathGuardSemanticFacts
{
	private readonly CancellationToken _token;

	private readonly SemanticModel _model;
	private readonly INamedTypeSymbol? _numberBase;
	private readonly INamedTypeSymbol? _interval;
	
	/// <summary>Uses the supplied semantic model and cancellation token for guard analysis.</summary>
	public MathGuardSemanticFacts(SemanticModel model, CancellationToken token)
	{
		_model = model;
		_token = token;

		_numberBase = model.Compilation.GetTypeByMetadataName("System.Numerics.INumberBase`1");
		_interval = model.Compilation.GetTypeByMetadataName("MathForge.Intervals.Interval`1");
	}

	internal bool IsEnumType(ITypeSymbol type)
		=> SymbolEquals(type, _model.Compilation.GetSpecialType(SpecialType.System_Enum));

	internal bool IsInterval(ITypeSymbol type)
		=> _interval is not null && SymbolEquals(type.OriginalDefinition, _interval);

	internal bool IsZero(IOperation operation)
		=> IsNumericConstant(operation, 0, "Zero");

	internal bool IsOne(IOperation expression) 
		=> IsNumericConstant(expression, 1, "One");

	internal bool IsNumberBase(ITypeSymbol type) 
		=> _numberBase is not null && SymbolEquals(type.OriginalDefinition, _numberBase);

	private bool IsNumericConstant(IOperation operation, int expected, string propertyName)
	{
		operation = MathGuardOperationFacts.Unwrap(operation);

		if (operation.ConstantValue is { HasValue: true, Value: { } value })
		{
			return value switch
			{
				byte x => x == expected,
				sbyte x => x == expected,
				short x => x == expected,
				ushort x => x == expected,
				int x => x == expected,
				uint x => x == expected,
				long x => x == expected,
				ulong x => x == (ulong)expected,
				float x => x == expected,
				double x => x == expected,
				decimal x => x == expected,
				_ => false
			};
		}

		if (operation is not IPropertyReferenceOperation { Property.IsStatic: true } property) 
			return false;
		
		return property.Property.Name == propertyName && (IsNumberBase(property.Property.ContainingType) || IsKnownNumericType(property.Property.ContainingType));
	}

	/// <summary>Tests whether the expression can be reused without changing the observed value or repeating side effects.</summary>
	public bool IsStable(IOperation? operation)
	{
		if (operation is null)
			return false;

		operation = MathGuardOperationFacts.Unwrap(operation);

		if (operation is ILocalReferenceOperation { Local.RefKind: not RefKind.None } or IParameterReferenceOperation { Parameter.RefKind: not RefKind.None })
			return false;

		if (operation is not (ILocalReferenceOperation or IParameterReferenceOperation) && !operation.ConstantValue.HasValue) 
			return false;
		
		return IsSupportedType(operation.Type);
	}
	
	private bool IsSupportedType(ITypeSymbol? type)
	{
		if (type is null)
			return false;

		return type.SpecialType switch
		{
			SpecialType.System_Boolean or 
				SpecialType.System_Byte or
				SpecialType.System_SByte or
				SpecialType.System_Int16 or
				SpecialType.System_UInt16 or
				SpecialType.System_Int32 or
				SpecialType.System_UInt32 or
				SpecialType.System_Int64 or
				SpecialType.System_UInt64 or
				SpecialType.System_Single or
				SpecialType.System_Double or
				SpecialType.System_Decimal or SpecialType.System_IntPtr or SpecialType.System_UIntPtr => true,
			
			_ => IsKnownNumericType(type) || (type is ITypeParameterSymbol parameter && parameter.ConstraintTypes.Any(constraint => IsNumberBase(constraint) || constraint.AllInterfaces.Any(IsNumberBase)))
		};
	}

	internal bool IsGenericMathComparison(IBinaryOperation operation)
	{
		if (operation.OperatorMethod is not { ContainingType: { } containing })
			return false;

		return new[] { "System.Numerics.IEqualityOperators`3", "System.Numerics.IComparisonOperators`3" }
			.Any(name => SymbolEquals(containing.OriginalDefinition, _model.Compilation.GetTypeByMetadataName(name)));
	}
	internal bool IsSpan(ITypeSymbol? type)
		=> type is INamedTypeSymbol named &&
		   (SymbolEquals(named.OriginalDefinition, _model.Compilation.GetTypeByMetadataName("System.Span`1")) ||
		    SymbolEquals(named.OriginalDefinition, _model.Compilation.GetTypeByMetadataName("System.ReadOnlySpan`1"))) &&
		   named.ContainingAssembly.Name is "System.Private.CoreLib" or "System.Runtime";
	
	internal bool IsKnownNumericType(ITypeSymbol? type)
	{
		if (type is null || type.TypeKind == TypeKind.TypeParameter)
			return false;

		if (type.SpecialType is SpecialType.System_Byte or SpecialType.System_SByte
			or SpecialType.System_Int16 or SpecialType.System_UInt16 or SpecialType.System_Int32
			or SpecialType.System_UInt32 or SpecialType.System_Int64 or SpecialType.System_UInt64
			or SpecialType.System_Single or SpecialType.System_Double or SpecialType.System_Decimal
			or SpecialType.System_IntPtr or SpecialType.System_UIntPtr)
			return true;

		if (SymbolEquals(type, _model.Compilation.GetTypeByMetadataName("MathForge.Numerics.UInt256")) && type.ContainingAssembly.Name == "MathForge.Mathematics")
			return true;

		return new[] { "System.Half", "System.Int128", "System.UInt128", "System.Numerics.BigInteger" }
			.Any(name => SymbolEquals(type, _model.Compilation.GetTypeByMetadataName(name))
			             && type.ContainingAssembly.Name is "System.Private.CoreLib" or "System.Runtime" or "System.Runtime.Numerics");
	}

	internal IOperation? GetOperation(ExpressionSyntax expression) 
		=> _model.GetOperation(expression, _token);

	internal ITypeSymbol? GetType(ExpressionSyntax expression)
		=> _model.GetTypeInfo(expression, _token).Type;

	internal bool SymbolEquals(ISymbol? left, ISymbol? right) 
		=> SymbolEqualityComparer.Default.Equals(left, right);
}