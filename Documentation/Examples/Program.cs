using System;
using MathForge.LinearAlgebra.Matrices;
using MathForge.LinearAlgebra.Vectors;
using MathForge.Numerical.LinearAlgebra.Decompositions;
using MathForge.Random.Generators.Philox;
using MathForge.Distributions.Univariate.Continuous.Normal;
using MathForge.Graphs.Pathfinding;
using MathForge.Graphs.Representations;

using MathForge.Geometry.Primitives;
using MathForge.Topology;
using MathForge.Numerics.Exceptions;
using MathForge.Fields;
using MathForge.Terrain.Hydrology;

#region LinearSystem
var coefficients = new Matrix<double>(2, 2, [4, 1, 1, 3]);
var factors = CholeskyDecomposition<double>.Factor(coefficients);
var solution = factors.Solve([6, 7]); // approximately [1, 2]
var reproduced = coefficients.Multiply(solution); // approximately [6, 7]
#endregion
if (Math.Abs(reproduced[0] - 6) > 1e-12 || Math.Abs(reproduced[1] - 7) > 1e-12)
    throw new Exception("Linear system example failed.");

#region Replay
var sequential = new Philox4x64(42);
var advanced = new Philox4x64(42);

for (var index = 0; index < 17; index++)
    sequential.NextUInt64();

advanced.Advance(17UL);
var sameNextValue = sequential.NextUInt64() == advanced.NextUInt64();
#endregion
if (!sameNextValue)
    throw new Exception("Counter advancement example failed.");

#region Normal
var normal = new NormalDistribution<double>(0, 1);
var threshold = normal.Quantile(0.95);
var upperTail = normal.SurvivalFunction(threshold); // approximately 0.05
var sample = normal.Sample(new Philox4x64(42));
#endregion
if (Math.Abs(upperTail - 0.05) > 1e-8 || !double.IsFinite(sample))
    throw new Exception("Distribution example failed.");

#region ShortestPath
var graph = new WeightedUndirectedGraph<string, double>();
graph.AddEdge("A", "B", 2);
graph.AddEdge("B", "C", 3);
graph.AddEdge("A", "C", 8);
var route = new Dijkstra<string>(graph).FindPath("A", "C");
#endregion
if (!route.Found || route.Distance != 5 || route.Path.Count != 3 || route.Path[0] != "A" || route.Path[1] != "B" || route.Path[2] != "C")
    throw new Exception("Shortest path example failed.");

#region GenericVectors
var displacement = new Vector2<int>(3, 4);
var magnitude = displacement.Length<double>(); // 5
var unit = displacement.Normalize<double>(); // (0.6, 0.8)
var transformed = new Matrix2x2<int>(2, 0, 0, 3) * displacement; // (6, 12)
#endregion
if (magnitude != 5 || transformed != new Vector2<int>(6, 12) || Math.Abs(unit.X - 0.6) > 1e-12)
    throw new Exception("Generic vector example failed.");

#region Neighbors
var neighborhood = Neighborhoods.Euclidean<int>(2);
Span<Point2<int>> neighbors = stackalloc Point2<int>[neighborhood.Count2D];
var neighborCount = neighborhood.GetNeighbors(new Point2<int>(10, 20), neighbors);
#endregion
if (neighborCount != 12)
    throw new Exception("Neighborhood example failed.");

#region Terrain
using var elevation = Field.Generate<float>(5, 5, (x, y) => (x + y) / 8f);
using var drainage = new Field<float>(5, 5);
FlowAccumulation.Compute(elevation, drainage);
#endregion
var outletTotal = 0f;
for (var y = 0; y < drainage.Height; y++)
for (var x = 0; x < drainage.Width; x++)
{
    if (drainage[x, y] < 1f)
        throw new Exception("Drainage count must include the cell itself.");
    if (x == 0 || y == 0 || x == drainage.Width - 1 || y == drainage.Height - 1)
        outletTotal += drainage[x, y];
}
if (outletTotal != 25f)
    throw new Exception("Drainage example did not account for all input cells.");

#region Guard
double[] weights = [0.2, 0.3, 0.5];
MathGuard.ThrowIfEmpty(weights);
MathGuard.ThrowIfAnyNotProbability(weights);
MathGuard.ThrowIfLengthMismatch(weights, 3, message: "Expected three probabilities.");
#endregion
#region StructuralGuards
var actualDimensions = (2, 3);
var expectedDimensions = (2, 3);
MathGuard.ThrowIfDimensionsMismatch(actualDimensions, expectedDimensions);
MathGuard.ThrowIfNotDefined(DayOfWeek.Monday);
#endregion

#region ArithmeticGuard
double intermediate = 12.5;
MathGuard.ThrowIfNotFinite(intermediate, MathGuardExceptionKind.Arithmetic, null,
    "The calculation produced a non-finite value.");
#endregion

try
{
    MathGuard.ThrowIfNotFinite(double.PositiveInfinity, MathGuardExceptionKind.Arithmetic,
        null, "The calculation produced a non-finite value.");
    throw new Exception("Arithmetic guard did not reject infinity.");
}
catch (ArithmeticException error) when (error.GetType() == typeof(ArithmeticException))
{
}

Console.WriteLine("All documentation examples passed.");
