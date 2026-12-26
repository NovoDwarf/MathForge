namespace MathForge.Optimization.Results;

/// <summary>
/// Best point and objective value, completed iterations and convergence status.
/// </summary>
public sealed record MultivariateResult(
	double[] Point, 
	double Value,
	int Iterations, 
	bool Converged);
