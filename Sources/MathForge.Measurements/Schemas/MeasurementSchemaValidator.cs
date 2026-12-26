using MathForge.Measurements.Schemas.DTOs;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Measurements.Schemas;

/// <summary>Checks identifiers, conversion factors and references between measurement definitions.</summary>
public sealed class MeasurementSchemaValidator : IMeasurementSchemaValidator
{
    /// <summary>Returns the validation errors found in the measurement schema.</summary>
    public IReadOnlyList<SchemaValidationError> Validate(MeasurementSchema schema)
    {
        MathGuard.ThrowIfNull(schema);
       
        var errors = new List<SchemaValidationError>();
        var quantities = new Dictionary<string, QuantityDto>(StringComparer.Ordinal);
        var systems = new HashSet<string>(StringComparer.Ordinal);
        var units = new Dictionary<string, UnitDto>(StringComparer.Ordinal);
        var prefixes = new HashSet<string>(StringComparer.Ordinal);

        for (var i = 0; i < schema.Quantities.Count; i++)
        {
            var item = schema.Quantities[i];
            CheckId(item.Id, $"Quantities[{i}].Id", quantities.TryAdd(item.Id, item));
            
            if (item.Dimension.Keys.Any(string.IsNullOrWhiteSpace))
            {
                errors.Add(new SchemaValidationError("InvalidDimension", $"Quantities[{i}].Dimension", "Dimension keys must be nonempty."));
            }
        }

        for (var i = 0; i < schema.Systems.Count; i++)
        {
            var item = schema.Systems[i];
            CheckId(item.Id, $"Systems[{i}].Id", systems.Add(item.Id));
        }

        for (var i = 0; i < schema.Prefixes.Count; i++)
        {
            var item = schema.Prefixes[i];
            CheckId(item.Id, $"Prefixes[{i}].Id", prefixes.Add(item.Id));
        }

        for (var i = 0; i < schema.Units.Count; i++)
        {
            var item = schema.Units[i];
            var path = $"Units[{i}]";
          
            CheckId(item.Id, $"{path}.Id", units.TryAdd(item.Id, item));
           
            if (!quantities.ContainsKey(item.QuantityId) || !systems.Contains(item.SystemId))
            {
                errors.Add(new SchemaValidationError("InvalidReference", path, "Unit references an unknown quantity or system."));
            }

            if (!double.IsFinite(item.Factor) || NumericUtils.AreEqual(item.Factor, 0) || !double.IsFinite(item.Offset))
            {
                errors.Add(new SchemaValidationError("InvalidConversion", path, "Factor must be finite and nonzero; offset must be finite."));
            }
        }

        for (var i = 0; i < schema.Quantities.Count; i++)
        {
            var item = schema.Quantities[i];
           
            if (!units.TryGetValue(item.CanonicalUnitId, out var canonical))
            {
                errors.Add(new SchemaValidationError("InvalidCanonicalUnit", $"Quantities[{i}].CanonicalUnitId", "Canonical unit must belong to the quantity and have factor 1 and offset 0."));
            }
            else if (!string.Equals(canonical.QuantityId, item.Id, StringComparison.Ordinal))
            {
                errors.Add(new SchemaValidationError("InvalidCanonicalUnit", $"Quantities[{i}].CanonicalUnitId", "Canonical unit must belong to the quantity and have factor 1 and offset 0."));
            }
            else if (!NumericUtils.AreEqual(canonical.Factor, 1) || !NumericUtils.AreEqual(canonical.Offset, 0))
            {
                errors.Add(new SchemaValidationError("InvalidCanonicalUnit", $"Quantities[{i}].CanonicalUnitId", "Canonical unit must belong to the quantity and have factor 1 and offset 0."));
            }
        }

        return errors;

        void CheckId(string id, string path, bool added)
        {
            if (string.IsNullOrWhiteSpace(id) || !added)
            {
                errors.Add(new SchemaValidationError("InvalidId", path, "Identifier must be nonempty and unique."));
            }
        }
    }
}
