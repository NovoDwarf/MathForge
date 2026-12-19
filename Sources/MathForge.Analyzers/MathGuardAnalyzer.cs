using System.Collections.Immutable;
using MathForge.Analyzers.Matching;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace MathForge.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class MathGuardAnalyzer : DiagnosticAnalyzer
{
    public const string DiagnosticId = "MFA001";
    internal const string HelperTypeName = "MathForge.Numerics.Exceptions.MathGuard";

    private static readonly DiagnosticDescriptor Rule = new(
        DiagnosticId, "Use MathGuard",
        "Replace this guard with MathGuard.{0}", "Usage",
        DiagnosticSeverity.Info, isEnabledByDefault: true,
        description: "Use shared mathematical guards while preserving exception details.");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(start =>
        {
            var helper = FindHelper(start.Compilation);
            
            if (helper is not null)
                start.RegisterSyntaxNodeAction(node => Analyze(node, helper), SyntaxKind.IfStatement);
        });
    }

    internal static INamedTypeSymbol? FindHelper(Compilation compilation)
    {
        var helper = compilation.GetTypeByMetadataName(HelperTypeName);
        return string.Equals(helper?.ContainingAssembly.Name, "MathForge.Mathematics", StringComparison.Ordinal)
            ? helper
            : null;
    }

    private static void Analyze(SyntaxNodeAnalysisContext context, INamedTypeSymbol helper)
    {
        var statement = (IfStatementSyntax)context.Node;
        var replacement = MathGuardReplacement.TryCreate(statement, context.SemanticModel, helper, context.CancellationToken);
        if (replacement is null)
        {
            return;
        }

        var invocation = (InvocationExpressionSyntax)replacement.Expression;
        var member = (MemberAccessExpressionSyntax)invocation.Expression;
        context.ReportDiagnostic(Diagnostic.Create(Rule, statement.IfKeyword.GetLocation(), member.Name.Identifier.ValueText));
    }
}
