using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace MathForge.Analyzers.Matching;

internal readonly record struct MathExceptionMatch
{
	public MathExceptionMatch(MathExceptionKind Kind,
		ExpressionSyntax Condition,
		ExpressionSyntax? ParameterName,
		ExpressionSyntax? ActualValue,
		ExpressionSyntax? Message)
	{
		this.Kind = Kind;
		this.Condition = Condition;
		this.ParameterName = ParameterName;
		this.ActualValue = ActualValue;
		this.Message = Message;
	}

	public MathExceptionKind Kind { get; }
	public ExpressionSyntax Condition { get; }
	public ExpressionSyntax? ParameterName { get; }
	public ExpressionSyntax? ActualValue { get; }
	public ExpressionSyntax? Message { get; }

	public void Deconstruct(out MathExceptionKind Kind, out ExpressionSyntax Condition, out ExpressionSyntax? ParameterName, out ExpressionSyntax? ActualValue, out ExpressionSyntax? Message)
	{
		Kind = this.Kind;
		Condition = this.Condition;
		ParameterName = this.ParameterName;
		ActualValue = this.ActualValue;
		Message = this.Message;
	}
}