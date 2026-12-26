using System.Numerics;

namespace MathForge.Measurements.Units;

public sealed class UnitCatalog<T> where T : INumber<T>
{
	private readonly Dictionary<string, Unit<T>> _units = new(StringComparer.Ordinal);

	public void Register(Unit<T> unit) 
		=> _units.Add(unit.Id, unit);

	public Unit<T> Get(string id)
		=> _units[id];

	public bool TryGet(string id, out Unit<T>? unit)
		=> _units.TryGetValue(id, out unit);

	public IEnumerable<Unit<T>> FindByQuantity(string quantityId)
		=> _units.Values.Where(x => string.Equals(x.QuantityId, quantityId, StringComparison.Ordinal));

	public IEnumerable<Unit<T>> FindBySystem(string systemId) 
		=> _units.Values.Where(x => string.Equals(x.SystemId, systemId, StringComparison.Ordinal));
}