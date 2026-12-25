namespace MathForge.Numerics.Exceptions;

/// <summary>Preserves the exception contract of an explicit argument check without an actual value.</summary>
/// <remarks>The exception kind is inspected only if the guard condition is satisfied.</remarks>
public enum MathGuardExceptionKind
{
	/// <summary>Use the message-and-parameter ArgumentException constructor.</summary>
	Argument,
	
	/// <summary>Use the parameter-and-message ArgumentOutOfRangeException constructor.</summary>
	OutOfRange,
	
	/// <summary>Use the parameter-only ArgumentOutOfRangeException constructor.</summary>
	OutOfRangeDefault
}