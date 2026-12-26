using Microsoft.CodeAnalysis;

namespace MathForge.SourceGenerators.Core.Diagnostics;

/// <summary>Defines diagnostics raised while generating properties.</summary>
public static class PropertiesDiagnostics
{
	/// <summary>Reports a failure to generate a property for the annotated member.</summary>
	public static readonly DiagnosticDescriptor ErrorGeneratingProperty = new DiagnosticDescriptor(
			id: "MSP001",
			title: "Error generating properties",
			messageFormat: "Error generating properties for {0}: {1}",
			category: "Generation",
			defaultSeverity: DiagnosticSeverity.Error,
			isEnabledByDefault: true,
			description: "Error generating properties for {0}: {1}.");

}