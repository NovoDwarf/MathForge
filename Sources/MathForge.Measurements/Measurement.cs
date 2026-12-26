using System.Numerics;
using MathForge.Measurements.Units;

namespace MathForge.Measurements;

/// <summary>Associates a numeric magnitude with the unit in which it is expressed.</summary>
/// <typeparam name="T">Numeric representation of the measured values.</typeparam>
/// <param name="Value">Magnitude expressed in the supplied unit.</param>
/// <param name="Unit">Unit of the measured value.</param>
public readonly record struct Measurement<T>(T Value, Unit<T> Unit) where T : INumber<T>;