using System.Numerics;
using MathForge.Measurements.Dimensions;
using MathForge.Measurements.Quantities;
using MathForge.Measurements.Units;

namespace MathForge.Measurements.Schemas;

/// <summary>Resolves schema references and builds a typed measurement catalog.</summary>
/// <typeparam name="T">Numeric representation of the measured values.</typeparam>
public sealed class MeasurementSchemaLoader<T> : IMeasurementSchemaLoader<T> where T : INumber<T>
{
    /// <summary>Builds the measurement catalog from the supplied schema.</summary>
    public MeasurementCatalog<T> Load(MeasurementSchema schema)
    {
        var errors = new MeasurementSchemaValidator().Validate(schema);
      
        if (errors.Count != 0)
            throw new ArgumentException(string.Join(Environment.NewLine, errors.Select(error => $"{error.Path}: {error.Message}")), nameof(schema));

        var quantities = schema.Quantities.Select(item => new Quantity
        {
            Id = item.Id, DisplayName = item.DisplayName, CanonicalUnitId = item.CanonicalUnitId,
            Dimension = new Dimension(item.Dimension)
        });
        
        var systems = schema.Systems.Select(item => new UnitSystem { Id = item.Id, DisplayName = item.DisplayName });
        var prefixes = schema.Prefixes.Select(item => new Prefix { Id = item.Id, DisplayName = item.DisplayName, Power = item.Power });
        
        var units = schema.Units.Select(item => new Unit<T>
        {
            Id = item.Id, DisplayName = item.DisplayName, QuantityId = item.QuantityId, SystemId = item.SystemId,
            Dimension = new Dimension(schema.Quantities.First(quantity => string.Equals(quantity.Id, item.QuantityId, StringComparison.Ordinal)).Dimension),
            AllowPrefixes = item.AllowPrefixes, Factor = T.CreateChecked(item.Factor), Offset = T.CreateChecked(item.Offset)
        });
        
        return new MeasurementCatalog<T>(quantities, units, systems, prefixes);
    }
}
