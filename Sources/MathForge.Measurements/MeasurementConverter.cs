using System.Numerics;
using MathForge.Measurements.Units;
using MathForge.Numerics.Exceptions;

namespace MathForge.Measurements;

/// <summary>Converts measurements between compatible units via their canonical representation.</summary>
/// <typeparam name="T">Numeric representation of the measured values.</typeparam>
public sealed class MeasurementConverter<T> where T : INumber<T>
{
    /// <summary>Returns the measurement expressed in the requested target unit.</summary>
    public Measurement<T> Convert(Measurement<T> measurement, Unit<T> target)
    {
        MathGuard.ThrowIfNull(measurement.Unit);
        MathGuard.ThrowIfNull(target);

        if (!string.Equals(measurement.Unit.QuantityId, target.QuantityId, StringComparison.Ordinal))
        {
            throw new ArgumentException("Units must represent the same quantity.", nameof(target));
        }

        if (!T.IsFinite(measurement.Unit.Factor) || T.IsZero(measurement.Unit.Factor))
        {
            throw new ArgumentException("Unit conversion must have a finite nonzero factor and finite offset.");
        }

        if (!T.IsFinite(measurement.Unit.Offset))
        {
            throw new ArgumentException("Unit conversion must have a finite nonzero factor and finite offset.");
        }

        if (!T.IsFinite(target.Factor))
        {
            throw new ArgumentException("Unit conversion must have a finite nonzero factor and finite offset.");
        }

        if (T.IsZero(target.Factor) || !T.IsFinite(target.Offset))
        {
            throw new ArgumentException("Unit conversion must have a finite nonzero factor and finite offset.");
        }

        var canonical = measurement.Value * measurement.Unit.Factor + measurement.Unit.Offset;
        return new Measurement<T>((canonical - target.Offset) / target.Factor, target);
    }
}
