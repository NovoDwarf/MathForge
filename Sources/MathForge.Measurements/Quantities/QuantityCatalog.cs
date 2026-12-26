using MathForge.Measurements.Dimensions;

namespace MathForge.Measurements.Quantities;

/// <summary>Registers quantities and supports lookup by identifier or physical dimension.</summary>
public sealed class QuantityCatalog
{
	private readonly Dictionary<string, Quantity> _quantities = new(StringComparer.Ordinal);

	/// <summary>Gets the quantity definitions in this collection.</summary>
	public IReadOnlyCollection<Quantity> Quantities => _quantities.Values;

	/// <summary>Adds a definition to the catalog under its identifier.</summary>
	public void Register(Quantity quantity) 
		=> _quantities.Add(quantity.Id, quantity);

	/// <summary>Looks up a registered definition by identifier.</summary>
	public Quantity Get(string id) 
		=> _quantities[id];

	/// <summary>Attempts to read the cell without throwing for out-of-range coordinates.</summary>
	public bool TryGet(string id, out Quantity? quantity) 
		=> _quantities.TryGetValue(id, out quantity);

	/// <summary>Enumerates the quantities having the specified physical dimension.</summary>
	public IEnumerable<Quantity> FindByDimension(Dimension dimension)
		=> _quantities.Values.Where(x => x.Dimension.Equals(dimension));
}