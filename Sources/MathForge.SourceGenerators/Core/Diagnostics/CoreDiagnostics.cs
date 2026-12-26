using Microsoft.CodeAnalysis;

namespace MathForge.SourceGenerators.Core.Diagnostics;

/// <summary>Defines diagnostics for generating mathematical entity members.</summary>
public static class CoreDiagnostics
{
	/// <summary>Reports an entity declaration that cannot accept generated members.</summary>
	public static readonly DiagnosticDescriptor ClassMustBePartial = new(
		"MFC001",
		"Entity must be partial",
		"Type '{0}' contains EntityParameter members and must be declared partial",
		"MathForge.Entity",
		DiagnosticSeverity.Error,
		true);

	/// <summary>Reports a member that cannot be used as an entity parameter.</summary>
	public static readonly DiagnosticDescriptor UnsupportedMember = new(
		"MFC002",
		"Unsupported entity parameter member",
		"Member '{0}' is not a writable field or property and cannot be used as an entity parameter",
		"MathForge.Entity",
		DiagnosticSeverity.Error,
		true);
}