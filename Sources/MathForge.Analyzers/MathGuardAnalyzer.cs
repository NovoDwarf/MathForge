using System.Collections.Immutable;
using MathForge.Analyzers.Matching;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace MathForge.Analyzers;

/// <summary>Detects checks expressible through MathGuard and suspicious parameter-name arguments.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class MathGuardAnalyzer : DiagnosticAnalyzer
{
    /// <summary>Identifies the diagnostic suggesting a dedicated MathGuard call.</summary>
    public const string DiagnosticId = "MFA001";
    /// <summary>Identifies a message passed in the parameter-name position.</summary>
    public const string ArgumentOrderDiagnosticId = "MFA002";
   
    internal const string HelperTypeName = "MathForge.Numerics.Exceptions.MathGuard";

    private static readonly DiagnosticDescriptor Rule = new(
        DiagnosticId, "Use MathGuard",
        "Replace this guard with MathGuard.{0}", "Usage",
        DiagnosticSeverity.Info, isEnabledByDefault: true,
        description: "Use a dedicated MathGuard method to check the argument.");

    private static readonly DiagnosticDescriptor ArgumentOrderRule = new(
        ArgumentOrderDiagnosticId, "Check MathGuard argument order",
        "This parameter name looks like an error message", "Usage",
        DiagnosticSeverity.Info, isEnabledByDefault: true,
        description: "Check whether a sentence was accidentally passed as the parameter name instead of the message.");

    /// <summary>Lists the guard replacement and argument-order rules.</summary>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule, ArgumentOrderRule];

    /// <summary>Registers syntax analysis for guard checks and diagnostic argument order.</summary>
    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(start =>
        {
            var helper = FindHelper(start.Compilation);
            
            if (helper is not null)
            {
                start.RegisterSyntaxNodeAction(node => Analyze(node, helper), SyntaxKind.IfStatement, SyntaxKind.ForEachStatement);
                start.RegisterSyntaxNodeAction(node => AnalyzeInvocation(node, helper), SyntaxKind.InvocationExpression);
            }
        });
    }

    internal static INamedTypeSymbol? FindHelper(Compilation compilation)
    {
        var helper = compilation.GetTypeByMetadataName(HelperTypeName);
        return string.Equals(helper?.ContainingAssembly.Name, "MathForge.Mathematics", StringComparison.Ordinal)
            ? helper
            : null;
    }

    private static void AnalyzeInvocation(SyntaxNodeAnalysisContext context, INamedTypeSymbol helper)
    {
        var invocation = (InvocationExpressionSyntax)context.Node;
        if (StandardArgumentGuard.TryCreate(invocation, context.SemanticModel, helper, context.CancellationToken) is { } call)
        {
            var member = (MemberAccessExpressionSyntax)call.Expression;
            context.ReportDiagnostic(Diagnostic.Create(Rule, invocation.Expression.GetLocation(), member.Name.Identifier.ValueText));
            return;
        }

        if (MathGuardArgumentOrderReplacement.TryCreate(invocation, context.SemanticModel, helper, context.CancellationToken) is { } fix)
            context.ReportDiagnostic(Diagnostic.Create(ArgumentOrderRule, fix.Location));
    }

    private static void Analyze(SyntaxNodeAnalysisContext context, INamedTypeSymbol helper)
    {
        var statement = (StatementSyntax)context.Node;
       
        if (statement is IfStatementSyntax inner && MathGuardForEachReplacement.DirectLoop(inner) is { } loop &&
            MathGuardForEachReplacement.TryCreate(loop, context.SemanticModel, helper, context.CancellationToken) is not null)
            return;

        var replacement = statement switch
        {
            IfStatementSyntax conditional => MathGuardReplacement.TryCreate(conditional, context.SemanticModel, helper, context.CancellationToken),
            ForEachStatementSyntax forEach => MathGuardForEachReplacement.TryCreate(forEach, context.SemanticModel, helper, context.CancellationToken),
            _ => null
        };
       
        if (replacement is null)
            return;
        
        var invocation = (InvocationExpressionSyntax)replacement.Expression;
        var member = (MemberAccessExpressionSyntax)invocation.Expression;
       
        context.ReportDiagnostic(Diagnostic.Create(Rule, (statement is IfStatementSyntax conditionalStatement ? conditionalStatement.IfKeyword : ((ForEachStatementSyntax)statement).ForEachKeyword).GetLocation(), member.Name.Identifier.ValueText));
    }
}
