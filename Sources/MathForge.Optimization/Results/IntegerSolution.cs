using System.Numerics;

namespace MathForge.Optimization.Results;

/// <summary>Best feasible solution found by a bounded integer optimization.</summary>
/// <param name="Counts">Selected counts in input variable order, in an independently owned array.</param>
/// <param name="Value">Exact linear objective value.</param>
/// <param name="IsOptimal">Whether the search proved optimality before exhausting its node budget.</param>
public readonly record struct IntegerSolution(int[] Counts, BigInteger Value, bool IsOptimal);
