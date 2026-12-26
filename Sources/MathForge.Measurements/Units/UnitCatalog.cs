using System.Numerics;

namespace MathForge.Measurements.Units;

/// <summary>Registers units and groups them by quantity and measurement system.</summary>
/// <typeparam name="T">Numeric representation of the measured values.</typeparam>
public sealed class UnitCatalog<T> where T : INumber<T>
{
	private readonly Dictionary<string, Unit<T>> _units = new(StringComparer.Ordinal);

	/// <summary>Adds a definition to the catalog under its identifier.</summary>
	public void Register(Unit<T> unit) 
		=> _units.Add(unit.Id, unit);

	/// <summary>Looks up a registered definition by identifier.</summary>
	public Unit<T> Get(string id)
		=> _units[id];

	/// <summary>Attempts to read the cell without throwing for out-of-range coordinates.</summary>
	public bool TryGet(string id, out Unit<T>? unit)
		=> _units.TryGetValue(id, out unit);

	/// <summary>Enumerates the units registered for a quantity.</summary>
	public IEnumerable<Unit<T>> FindByQuantity(string quantityId)
		=> _units.Values.Where(x => string.Equals(x.QuantityId, quantityId, StringComparison.Ordinal));

	/// <summary>Enumerates the units belonging to the selected measurement system.</summary>
	public IEnumerable<Unit<T>> FindBySystem(string systemId) 
		=> _units.Values.Where(x => string.Equals(x.SystemId, systemId, StringComparison.Ordinal));
}