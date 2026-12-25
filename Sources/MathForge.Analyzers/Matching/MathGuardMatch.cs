using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace MathForge.Analyzers.Matching;

internal readonly record struct MathGuardMatch
{
	public MathGuardMatch(MathGuardKind Kind, ExpressionSyntax Value, ExpressionSyntax? Bound = null, ExpressionSyntax? UpperBound = null)
	{
		this.Kind = Kind;
		this.Value = Value;
		this.Bound = Bound;
        this.UpperBound = UpperBound;
	}

	public MathGuardKind Kind { get; }
	public ExpressionSyntax Value { get; }
	public ExpressionSyntax? Bound { get; }
    public ExpressionSyntax? UpperBound { get; }

	public void Deconstruct(out MathGuardKind Kind, out ExpressionSyntax Value, out ExpressionSyntax? Bound)
	{
		Kind = this.Kind;
		Value = this.Value;
		Bound = this.Bound;
	}
}