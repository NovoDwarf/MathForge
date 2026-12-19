using System.Numerics;

namespace MathForge.Graphics.Rasterization;

public readonly record struct RasterPixel<TCoordinate, TCoverage>(TCoordinate X, TCoordinate Y, TCoverage Coverage)
	where TCoordinate : IBinaryInteger<TCoordinate>
	where TCoverage : IFloatingPoint<TCoverage>;