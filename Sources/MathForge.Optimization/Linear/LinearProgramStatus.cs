namespace MathForge.Optimization.Linear;

/// <summary>Termination reason for a linear program.</summary>
public enum LinearProgramStatus
{
    /// <summary>A finite optimum was found.</summary>
    Optimal,
   
    /// <summary>No feasible point exists.</summary>
    Infeasible,
    
    /// <summary>The objective can increase without bound.</summary>
    Unbounded,
    
    /// <summary>The pivot budget was exhausted.</summary>
    IterationLimit
}
