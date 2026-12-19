using System.Numerics;

namespace MathForge.Measurements.Units;

public sealed class UnitCatalog<T> where T : INumber<T>
{
	private readonly Dictionary<string, Unit<T>> _units = new(StringComparer.Ordinal);

	public void Register(Unit<T> unit)
	{
		_units.Add(unit.Id, unit);
	}

	public Unit<T> Get(string id)
	{
		return _units[id];
	}

	public bool TryGet(string id, out Unit<T>? unit)
	{
		return _units.TryGetValue(id, out unit);
	}

	public IEnumerable<Unit<T>> FindByQuantity(string quantityId)
	{
		return _units.Values.Where(x => string.Equals(x.QuantityId, quantityId, StringComparison.Ordinal));
	}

	public IEnumerable<Unit<T>> FindBySystem(string systemId)
	{
		return _units.Values.Where(x => string.Equals(x.SystemId, systemId, StringComparison.Ordinal));
	}
}