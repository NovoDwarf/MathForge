using System.Text.Json;
using MathForge.Measurements;
using MathForge.Measurements.Schemas;

namespace MathForge.Maui.Systems.Algorithms.Services;

internal static class MeasurementResources
{
    internal static MeasurementCatalog<double> Load()
    {
        return new MeasurementSchemaLoader<double>().Load(new MeasurementSchema
        {
            Quantities = Read<QuantityDto>("Quantities"),
            Units = Read<UnitDto>("Units"),
            Systems = Read<UnitSystemDto>("Systems"),
            // The unprefixed unit already appears in Units.
            Prefixes = Read<PrefixDto>("Prefixes").Where(p => p.Id != string.Empty || p.Power != 0).ToList()
        });
    }

    private static List<T> Read<T>(string name)
    {
        using var stream = typeof(MeasurementResources).Assembly.GetManifestResourceStream($"Measurements.{name}.json")
            ?? throw new FileNotFoundException(name);
        return JsonSerializer.Deserialize<List<T>>(stream, JsonSerializerOptions.Web)
            ?? throw new InvalidDataException(name);
    }
}
