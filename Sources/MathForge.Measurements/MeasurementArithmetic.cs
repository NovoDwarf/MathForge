using System.Numerics;
using MathForge.Measurements.Dimensions;
using MathForge.Measurements.Units;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Measurements;

/// <summary>Combines measurements while checking unit and dimensional compatibility.</summary>
/// <typeparam name="T">Numeric representation of the measured values.</typeparam>
public sealed class MeasurementArithmetic<T> : IMeasurementArithmetic<T> where T : INumber<T>
{
    private readonly MeasurementCatalog<T> _catalog;
    private readonly MeasurementConverter<T> _converter = new();

    /// <summary>Uses the specified catalog to resolve units during arithmetic.</summary>
    public MeasurementArithmetic(MeasurementCatalog<T> catalog)
    {
        _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
    }

    /// <summary>Adds compatible measurements after reconciling their units.</summary>
    public Measurement<T> Add(Measurement<T> left, Measurement<T> right)
    {
        var converted = _converter.Convert(right, left.Unit);
        return new Measurement<T>(left.Value + converted.Value, left.Unit);
    }

    /// <summary>Subtracts the second measurement from the first in compatible units.</summary>
    public Measurement<T> Subtract(Measurement<T> left, Measurement<T> right)
    {
        var converted = _converter.Convert(right, left.Unit);
        return new Measurement<T>(left.Value - converted.Value, left.Unit);
    }

    /// <summary>Multiplies magnitudes and combines the dimensions of the operands.</summary>
    public Measurement<T> Multiply(Measurement<T> left, Measurement<T> right) => Combine(left, right, false);
    /// <summary>Divides the first magnitude by the second and forms the quotient dimension.</summary>
    public Measurement<T> Divide(Measurement<T> left, Measurement<T> right) => Combine(left, right, true);

    private Measurement<T> Combine(Measurement<T> left, Measurement<T> right, bool divide)
    {
        MathGuard.ThrowIfNull(left.Unit);
        MathGuard.ThrowIfNull(right.Unit);
       
        if (!NumericUtils.AreEqual(left.Unit.Offset, T.Zero))
            throw new InvalidOperationException("Units with an offset cannot be multiplied or divided.");
        
        if (!NumericUtils.AreEqual(right.Unit.Offset, T.Zero))
            throw new InvalidOperationException("Units with an offset cannot be multiplied or divided.");

        var leftDimension = left.Unit.Dimension ?? _catalog.GetQuantity(left.Unit.QuantityId).Dimension;
        var rightDimension = right.Unit.Dimension ?? _catalog.GetQuantity(right.Unit.QuantityId).Dimension;
        var dimension = divide ? leftDimension / rightDimension : leftDimension * rightDimension;
        var factor = divide ? left.Unit.Factor / right.Unit.Factor : left.Unit.Factor * right.Unit.Factor;
       
        MathGuard.ThrowIfNotFinite(factor);
        MathGuard.ThrowIfZero(factor);
        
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
