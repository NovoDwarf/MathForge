namespace MathForge.Algorithms.Searching;

/// <summary>Records one binary search probe and its inclusive search bounds.</summary>
/// <typeparam name="T">Element type ordered by its natural comparison.</typeparam>
/// <param name="Left">First candidate index, inclusive.</param>
/// <param name="Middle">Index examined at this step.</param>
/// <param name="Right">Last candidate index, inclusive.</param>
/// <param name="Value">Value being sought.</param>
/// <param name="Current">Element read at the middle index.</param>
public readonly record struct SearchStep<T>(int Left, int Middle, int Right, T Value, T Current);