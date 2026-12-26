using MathForge.SourceGenerators.Utilities;
using MathForge.SourceGenerators.Vectors.Entities;
using Microsoft.CodeAnalysis;

namespace MathForge.SourceGenerators.Vectors.Emitters;

internal sealed class VectorConstantsEmitter
{
    private static readonly string[] CoordinateNames = ["X", "Y", "Z", "W"];

    public string Emit(VectorModel model)
    {
        var members = new List<string> { EmitZero(model), EmitOne(model) };

        members.AddRange(EmitUnitVectors(model));

        if (model.Dimension == 2)
            members.AddRange(EmitDirections(model));

        return string.Join("\n\n", members);
    }

    private static string EmitZero(VectorModel model)
    {
        var typeName = GeneratorUtils.GetTypeName(model.Symbol);
        var coordinates = string.Join(", ", Enumerable.Repeat(model.IsGeneric ? $"{GeneratorUtils.GetTypeName(model.ScalarType)}.Zero" : $"default({GeneratorUtils.GetTypeName(model.ScalarType)})", model.Dimension));

        return $"/// <summary>Returns the vector with every coordinate set to zero.</summary>\npublic static {typeName} Zero => new({coordinates});";
    }

    private static string EmitOne(VectorModel model)
    {
        var typeName = GeneratorUtils.GetTypeName(model.Symbol);
        var scalarType = GeneratorUtils.GetTypeName(model.ScalarType);
        var coordinates = string.Join(", ", Enumerable.Repeat(model.IsGeneric ? $"{scalarType}.One" : $"({scalarType})1", model.Dimension));

        return $"/// <summary>Returns the vector with every coordinate set to one.</summary>\npublic static {typeName} One => new({coordinates});";
    }

    private static IEnumerable<string> EmitUnitVectors(VectorModel model)
    {
        var typeName = GeneratorUtils.GetTypeName(model.Symbol);
        var scalarType = GeneratorUtils.GetTypeName(model.ScalarType);

        for (var i = 0; i < model.Dimension; i++)
        {
            var i1 = i;
            var coordinates = Enumerable.Range(0, model.Dimension).Select(index => index == i1 ? (model.IsGeneric ? $"{scalarType}.One" : $"({scalarType})1") : (model.IsGeneric ? $"{scalarType}.Zero" : $"default({scalarType})"));
            var values = string.Join(", ", coordinates);
            var name = CoordinateNames[i];

            yield return $"/// <summary>Returns the unit vector along the positive {name} axis.</summary>\npublic static {typeName} Unit{name} => new({values});";
        }
    }

    private static IEnumerable<string> EmitDirections(VectorModel model)
    {
        var typeName = GeneratorUtils.GetTypeName(model.Symbol);
        var scalarType = GeneratorUtils.GetTypeName(model.ScalarType);

        if (model.IsGeneric)
        {
            yield return $"/// <summary>Points one unit along positive Y.</summary>\npublic static {typeName} Up => UnitY;";
            yield return $"/// <summary>Points one unit along positive X.</summary>\npublic static {typeName} Right => UnitX;";
            yield break;
        }

        yield return $"/// <summary>Points one unit along positive Y.</summary>\npublic static {typeName} Up => new(default({scalarType}), ({scalarType})1);";
        yield return $"/// <summary>Points one unit along negative Y.</summary>\npublic static {typeName} Down => new(default({scalarType}), ({scalarType})(-1));";
        yield return $"/// <summary>Points one unit along negative X.</summary>\npublic static {typeName} Left => new(({scalarType})(-1), default({scalarType}));";
        yield return $"/// <summary>Points one unit along positive X.</summary>\npublic static {typeName} Right => new(({scalarType})1, default({scalarType}));";
    }
}