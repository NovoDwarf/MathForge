using System.Numerics;
using MathForge.Measurements.Dimensions;
using MathForge.Measurements.Units;

namespace MathForge.Measurements;

public sealed class MeasurementArithmetic<T> : IMeasurementArithmetic<T> where T : INumber<T>
{
    private readonly MeasurementCatalog<T> _catalog;
    private readonly MeasurementConverter<T> _converter = new();

    public MeasurementArithmetic(MeasurementCatalog<T> catalog)
    {
        _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
    }

    public Measurement<T> Add(Measurement<T> left, Measurement<T> right)
    {
        var converted = _converter.Convert(right, left.Unit);
        return new Measurement<T>(left.Value + converted.Value, left.Unit);
    }

    public Measurement<T> Subtract(Measurement<T> left, Measurement<T> right)
    {
        var converted = _converter.Convert(right, left.Unit);
        return new Measurement<T>(left.Value - converted.Value, left.Unit);
    }

    public Measurement<T> Multiply(Measurement<T> left, Measurement<T> right) => Combine(left, right, false);
    public Measurement<T> Divide(Measurement<T> left, Measurement<T> right) => Combine(left, right, true);

    private Measurement<T> Combine(Measurement<T> left, Measurement<T> right, bool divide)
    {
        ArgumentNullException.ThrowIfNull(left.Unit);
        ArgumentNullException.ThrowIfNull(right.Unit);
        if (left.Unit.Offset != T.Zero || right.Unit.Offset != T.Zero)
        {
            throw new InvalidOperationException("Units with an offset cannot be multiplied or divided.");
        }

        var leftDimension = left.Unit.Dimension ?? _catalog.GetQuantity(left.Unit.QuantityId).Dimension;
        var rightDimension = right.Unit.Dimension ?? _catalog.GetQuantity(right.Unit.QuantityId).Dimension;
        var dimension = divide ? leftDimension / rightDimension : leftDimension * rightDimension;
        var factor = divide ? left.Unit.Factor / right.Unit.Factor : left.Unit.Factor * right.Unit.Factor;
        if (!T.IsFinite(factor) || T.IsZero(factor))
        {
            throw new InvalidOperationException("The resulting unit factor is invalid or cannot be represented.");
        }

        var operation = divide ? "/" : "*";
        var id = $"({left.Unit.Id}{operation}{right.Unit.Id})";
        var unit = new Unit<T>
        {
            Id = id,
            DisplayName = id,
            QuantityId = id,
            SystemId = left.Unit.SystemId,
            Dimension = dimension,
            Factor = factor
        };
        return new Measurement<T>(divide ? left.Value / right.Value : left.Value * right.Value, unit);
    }
}
