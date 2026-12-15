using System.Numerics;
using MathForge.Geometry.Primitives;

namespace MathForge.Graphics;

/// <summary>
/// Represents a parametric intersection between two segments.
/// </summary>
public readonly record struct SegmentCrossing<T>(
	Point2<T> Position,
	T FirstParameter,
	T SecondParameter)
	where T : IFloatingPointIeee754<T>;
