namespace MathForge.Optimization;

public sealed record OptimizationResult(double Point, double Value, int Iterations, bool Converged);