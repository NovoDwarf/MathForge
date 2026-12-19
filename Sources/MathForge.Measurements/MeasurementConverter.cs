using System.Numerics;
using MathForge.Measurements.Units;

namespace MathForge.Measurements;

public sealed class MeasurementConverter<T> where T : INumber<T>
{
    public Measurement<T> Convert(Measurement<T> measurement, Unit<T> target)
    {
        ArgumentNullException.ThrowIfNull(measurement.Unit);
        ArgumentNullException.ThrowIfNull(target);

        if (!string.Equals(measurement.Unit.QuantityId, target.QuantityId, StringComparison.Ordinal))
        {
            throw new ArgumentException("Units must represent the same quantity.", nameof(target));
        }

        if (!T.IsFinite(measurement.Unit.Factor) || T.IsZero(measurement.Unit.Factor)
            || !T.IsFinite(measurement.Unit.Offset) || !T.IsFinite(target.Factor)
            || T.IsZero(target.Factor) || !T.IsFinite(target.Offset))
        {
            throw new ArgumentException("Unit conversion must have a finite nonzero factor and finite offset.");
        }

        var canonical = measurement.Value * measurement.Unit.Factor + measurement.Unit.Offset;
        return new Measurement<T>((canonical - target.Offset) / target.Factor, target);
    }
}
