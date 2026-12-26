using System.Numerics;

namespace MathForge.Measurements;

/// <summary>Defines arithmetic on quantities carrying unit metadata.</summary>
/// <typeparam name="T">Numeric representation of the measured values.</typeparam>
public interface IMeasurementArithmetic<T> where T : INumber<T>
{
	/// <summary>Adds compatible measurements after reconciling their units.</summary>
	public Measurement<T> Add(Measurement<T> left, Measurement<T> right);

	/// <summary>Subtracts the second measurement from the first in compatible units.</summary>
	public Measurement<T> Subtract(Measurement<T> left, Measurement<T> right);

	/// <summary>Multiplies magnitudes and combines the dimensions of the operands.</summary>
	public Measurement<T> Multiply(Measurement<T> left, Measurement<T> right);

	/// <summary>Divides the first magnitude by the second and forms the quotient dimension.</summary>
	public Measurement<T> Divide(Measurement<T> left, Measurement<T> right);
}