using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace MathForge.Analyzers.Matching;

internal readonly record struct ComparisonMatch
{
	public ComparisonMatch(BinaryOperatorKind Kind, IOperation Bound, bool IsZero)
	{
		this.Kind = Kind;
		this.Bound = Bound;
		this.IsZero = IsZero;
	}

	public BinaryOperatorKind Kind { get; }
	public IOperation Bound { get; }
	public bool IsZero { get; }

	public void Deconstruct(out BinaryOperatorKind Kind, out IOperation Bound, out bool IsZero)
	{
		Kind = this.Kind;
		Bound = this.Bound;
		IsZero = this.IsZero;
	}
}