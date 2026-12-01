namespace MathForge.Physics.Quantities;

/// <summary>A duration in seconds. Integration steps must be finite and positive.</summary>
public readonly record struct Duration(double Seconds);
