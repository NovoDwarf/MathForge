using MathForge.Measurements.Dimensions;

namespace MathForge.Measurements.Quantities;

public sealed class QuantityCatalog
{
	private readonly Dictionary<string, Quantity> _quantities = new(StringComparer.Ordinal);

	public IReadOnlyCollection<Quantity> Quantities => _quantities.Values;

	public void Register(Quantity quantity) 
		=> _quantities.Add(quantity.Id, quantity);

	public Quantity Get(string id) 
		=> _quantities[id];

	public bool TryGet(string id, out Quantity? quantity) 
		=> _quantities.TryGetValue(id, out quantity);

	public IEnumerable<Quantity> FindByDimension(Dimension dimension)
		=> _quantities.Values.Where(x => x.Dimension.Equals(dimension));
}