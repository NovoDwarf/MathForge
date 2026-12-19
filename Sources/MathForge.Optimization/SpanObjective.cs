using System.Numerics;

namespace MathForge.Optimization;

/// <summary>
/// Represents an objective function with contiguous read-only state.
/// </summary>
/// <typeparam name="T">The numeric type.</typeparam>
public delegate T SpanObjective<T>(ReadOnlySpan<T> state, T argument) where T : IFloatingPointIeee754<T>;