namespace MathForge.Numerics.Exceptions;

/// <summary>Selects the standard exception used when an invariant fails.</summary>
/// <remarks>The exception kind is inspected only if the guard condition is satisfied. Non-argument exceptions ignore the parameter name.</remarks>
public enum MathGuardExceptionKind
{
	/// <summary>Use the message-and-parameter ArgumentException constructor.</summary>
	Argument,
	
	/// <summary>Use the parameter-and-message ArgumentOutOfRangeException constructor.</summary>
	OutOfRange,
	
	/// <summary>Use the parameter-only ArgumentOutOfRangeException constructor.</summary>
	OutOfRangeDefault,

	/// <summary>Use ArithmeticException for a failed numerical calculation.</summary>
	Arithmetic,

	/// <summary>Use OverflowException for an unrepresentable result.</summary>
	Overflow,

	/// <summary>Use InvalidOperationException for an invalid object or algorithm state.</summary>
	InvalidOperation,

	/// <summary>Use DivideByZeroException for a zero divisor.</summary>
	DivideByZero
}