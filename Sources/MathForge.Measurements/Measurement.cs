using System.Numerics;
using MathForge.Measurements.Units;

namespace MathForge.Measurements;

public readonly record struct Measurement<T>(T Value, Unit<T> Unit) where T : INumber<T>;