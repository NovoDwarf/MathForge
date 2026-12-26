using System.Numerics;
using MathForge.Measurements.Quantities;
using MathForge.Measurements.Units;
using MathForge.Numerics;

namespace MathForge.Measurements;

public sealed class MeasurementCatalog<T> where T : INumber<T>
{
    private readonly Dictionary<string, Quantity> _quantities = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Unit<T>> _units = new(StringComparer.Ordinal);
    private readonly Dictionary<string, UnitSystem> _systems = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Prefix> _prefixes = new(StringComparer.Ordinal);

    public MeasurementCatalog(IEnumerable<Quantity> quantities, IEnumerable<Unit<T>> units,
        IEnumerable<UnitSystem> systems, IEnumerable<Prefix> prefixes)
    {
        foreach (var quantity in quantities)
        {
            _quantities.Add(quantity.Id, quantity);
        }

        foreach (var system in systems)
        {
            _systems.Add(system.Id, system);
        }

        foreach (var prefix in prefixes)
        {
            _prefixes.Add(prefix.Id, prefix);
        }

        foreach (var unit in units)
        {
            if (!_quantities.ContainsKey(unit.QuantityId) || !_systems.ContainsKey(unit.SystemId))
            {
                throw new ArgumentException($"Unit '{unit.Id}' references an unknown quantity or system.", nameof(units));
            }

            if (!T.IsFinite(unit.Factor) || T.IsZero(unit.Factor) || !T.IsFinite(unit.Offset))
            {
                throw new ArgumentException($"Unit '{unit.Id}' has an invalid conversion.", nameof(units));
            }

            _units.Add(unit.Id, unit);
        }

        foreach (var quantity in _quantities.Values)
        {
            if (!_units.TryGetValue(quantity.CanonicalUnitId, out var canonical)
                || canonical.QuantityId != quantity.Id || !NumericUtils.AreEqual(canonical.Factor, T.One) || !NumericUtils.AreEqual(canonical.Offset, T.Zero))
            {
                throw new ArgumentException($"Quantity '{quantity.Id}' has an invalid canonical unit.", nameof(quantities));
            }
        }
    }

    public IReadOnlyCollection<Quantity> Quantities => _quantities.Values;
    public IReadOnlyCollection<Unit<T>> Units => _units.Values;
    public IReadOnlyCollection<UnitSystem> Systems => _systems.Values;
    public IReadOnlyCollection<Prefix> Prefixes => _prefixes.Values;
    public Quantity GetQuantity(string id) => _quantities[id];
    public Unit<T> GetUnit(string id) => _units[id];
    public UnitSystem GetSystem(string id) => _systems[id];
    public Prefix GetPrefix(string id) => _prefixes[id];
}
