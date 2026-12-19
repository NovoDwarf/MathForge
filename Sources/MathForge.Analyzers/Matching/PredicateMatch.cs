using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace MathForge.Analyzers.Matching;

internal readonly record struct PredicateMatch
{
	public PredicateMatch(string Name,
		IOperation Value,
		bool Negated)
	{
		this.Name = Name;
		this.Value = Value;
		this.Negated = Negated;
	}

	public string Name { get; }
	public IOperation Value { get; }
	public bool Negated { get; }

	public void Deconstruct(out string Name, out IOperation Value, out bool Negated)
	{
		Name = this.Name;
		Value = this.Value;
		Negated = this.Negated;
	}
}