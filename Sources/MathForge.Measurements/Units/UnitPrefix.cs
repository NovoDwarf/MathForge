using System.Numerics;
using MathForge.Numerics;

namespace MathForge.Measurements.Units;

/// <summary>Applies a decimal prefix to a unit that permits scaling.</summary>
public static class UnitPrefix
{
    /// <summary>Returns the prefixed unit with its conversion factor scaled by the prefix.</summary>
    /// <typeparam name="T">Numeric representation of the measured values.</typeparam>
    public static Unit<T> Apply<T>(Unit<T> unit, Prefix prefix) where T : INumber<T>
    {
        ArgumentNullException.ThrowIfNull(unit);
        ArgumentNullException.ThrowIfNull(prefix);
        if (!unit.AllowPrefixes || !NumericUtils.AreEqual(unit.Offset, T.Zero))
        {
            throw new InvalidOperationException("This unit does not allow prefixes.");
        }

        var scale = Math.Pow(10, prefix.Power);
        if (!double.IsFinite(scale) || NumericUtils.AreEqual(scale, 0))
        {
            throw new ArgumentOutOfRangeException(nameof(prefix), "Prefix factor cannot be represented.");
        }

        var convertedScale = T.CreateChecked(scale);
        if (T.IsZero(convertedScale) || !NumericUtils.AreEqual(double.CreateChecked(convertedScale), scale))
        {
            throw new InvalidOperationException("Prefix factor cannot be represented by the numeric type.");
        }

        var factor = unit.Factor * convertedScale;
        if (!T.IsFinite(factor) || T.IsZero(factor))
        {
            throw new InvalidOperationException("The prefixed unit factor cannot be represented.");
        }

        return new Unit<T>
        {
            Id = prefix.Id + unit.Id,
            DisplayName = prefix.DisplayName + unit.DisplayName,
            QuantityId = unit.QuantityId,
            SystemId = unit.SystemId,
            Dimension = unit.Dimension,
            Factor = factor
        };
    }
}
