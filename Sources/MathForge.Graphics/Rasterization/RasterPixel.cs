using System.Numerics;

namespace MathForge.Graphics.Rasterization;

/// <summary>Associates integer pixel coordinates with fractional coverage.</summary>
/// <typeparam name="TCoordinate">Integer grid coordinate type.</typeparam>
/// <typeparam name="TCoverage">Floating-point type used for pixel coverage.</typeparam>
/// <param name="X">Coordinate along the X axis.</param>
/// <param name="Y">Coordinate along the Y axis.</param>
/// <param name="Coverage">Fraction of the pixel covered by the primitive.</param>
public readonly record struct RasterPixel<TCoordinate, TCoverage>(TCoordinate X, TCoordinate Y, TCoverage Coverage)
	where TCoordinate : IBinaryInteger<TCoordinate>
	where TCoverage : IFloatingPoint<TCoverage>;