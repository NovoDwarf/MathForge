using System.Numerics;

namespace MathForge.Measurements;

public interface IMeasurementArithmetic<T> where T : INumber<T>
{
	public Measurement<T> Add(Measurement<T> left, Measurement<T> right);

	public Measurement<T> Subtract(Measurement<T> left, Measurement<T> right);

	public Measurement<T> Multiply(Measurement<T> left, Measurement<T> right);

	public Measurement<T> Divide(Measurement<T> left, Measurement<T> right);
}