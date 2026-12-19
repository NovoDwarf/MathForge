using MathForge.SourceGenerators.Vectors.Enums;

namespace MathForge.SourceGenerators.Vectors.Entities;

internal readonly record struct NumericOperationResult(bool IsSupported, NumericTypeKind ResultType)
{
	public bool IsSupported { get; } = IsSupported;
	public NumericTypeKind ResultType { get; } = ResultType;
}