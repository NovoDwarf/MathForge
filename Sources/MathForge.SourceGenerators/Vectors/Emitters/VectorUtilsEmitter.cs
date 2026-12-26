using MathForge.SourceGenerators.Utilities;
using MathForge.SourceGenerators.Vectors.Entities;
using MathForge.SourceGenerators.Vectors.Enums;
using Microsoft.CodeAnalysis;

namespace MathForge.SourceGenerators.Vectors.Emitters;

internal sealed class VectorUtilityEmitter
{
    public string Emit(VectorModel model)
    {
        var members = new List<string>
        {
            EmitNearlyEquals(model),
            EmitToString(model)
        };
        if (!model.Symbol.GetMembers("Deconstruct").OfType<IMethodSymbol>().Any(method => method.Parameters.Length == model.Dimension))
            members.Add(EmitDeconstruct(model));
        if (!model.Symbol.GetMembers("Create").OfType<IMethodSymbol>().Any(method => method.IsStatic && method.Parameters.Length == model.Dimension))
        {
            var scalar = GeneratorUtils.GetTypeName(model.ScalarType);
            var typeName = GeneratorUtils.GetTypeName(model.Symbol);
            var parameters = string.Join(", ", model.Coordinates.Select(coordinate => $"{scalar} {coordinate.Name.ToLowerInvariant()}"));
            var arguments = string.Join(", ", model.Coordinates.Select(coordinate => coordinate.Name.ToLowerInvariant()));
            members.Add($"/// <summary>Creates a vector from coordinates in axis order.</summary>\npublic static {typeName} Create({parameters}) => new({arguments});");
        }


        return string.Join("\n\n", members);
    }


    private static string EmitDeconstruct(VectorModel model)
    {
        var parameters = string.Join(", ", model.Coordinates.Select(coordinate => $"out {GeneratorUtils.GetTypeName(coordinate.Type)} {coordinate.Name.ToLowerInvariant()}"));
        var assignments = string.Join("\n", model.Coordinates.Select(coordinate => $"        {coordinate.Name.ToLowerInvariant()} = {coordinate.Name};"));

        return $$"""
            /// <summary>Copies the coordinates to the corresponding output parameters.</summary>
            public void Deconstruct({{parameters}})
            {
            {{assignments}}
            }
            """;
    }

    private static string EmitNearlyEquals(VectorModel model)
    {
        var typeName = GeneratorUtils.GetTypeName(model.Symbol);
        var scalarType = GeneratorUtils.GetTypeName(model.ScalarType);
        if (model.IsGeneric)
        {
            var genericConditions = string.Join(" && ", model.Coordinates.Select(coordinate =>
                $"WithinTolerance({coordinate.Name}, other.{coordinate.Name}, epsilon)"));
            return $$"""
                /// <summary>Tests all coordinates with zero absolute tolerance.</summary>
                public bool NearlyEquals({{typeName}} other) => NearlyEquals(other, {{scalarType}}.Zero);

                /// <summary>Tests whether corresponding coordinates differ by at most the absolute tolerance.</summary>
                public bool NearlyEquals({{typeName}} other, {{scalarType}} epsilon)
                {
                    if (!{{scalarType}}.IsFinite(epsilon) || epsilon < {{scalarType}}.Zero)
                        throw new global::System.ArgumentOutOfRangeException(nameof(epsilon));

                    return {{genericConditions}};
                }

                private static bool WithinTolerance({{scalarType}} left, {{scalarType}} right, {{scalarType}} epsilon)
                {
                    if (left == right)
                        return true;
                    if (!{{scalarType}}.IsFinite(left) || !{{scalarType}}.IsFinite(right))
                        return false;
                    try
                    {
                        return checked(left >= right ? left - right : right - left) <= epsilon;
                    }
                    catch (global::System.OverflowException)
                    {
                        return false;
                    }
                }
                """;
        }

        var kind = NumericTypeRules.GetKind(model.ScalarType);

        var invalidTolerance = kind is NumericTypeKind.Float32 or NumericTypeKind.Float64
            ? $"!{scalarType}.IsFinite(epsilon) || epsilon < 0"
            : "epsilon < 0";

        var conditions = string.Join(" && ", model.Coordinates.Select(coordinate =>
            kind is NumericTypeKind.Byte or NumericTypeKind.Int32 or NumericTypeKind.Int64
                ? $"global::System.Math.Abs((decimal){coordinate.Name} - other.{coordinate.Name}) <= epsilon"
                : $"global::MathForge.Numerics.NumericUtils.Approximately<{scalarType}>({coordinate.Name}, other.{coordinate.Name}, epsilon)"));

        return $$"""
            /// <summary>Tests whether corresponding coordinates differ by at most the absolute tolerance.</summary>
            public bool NearlyEquals({{typeName}} other, {{scalarType}} epsilon = default)
            {
                if ({{invalidTolerance}})
                {
                    throw new global::System.ArgumentOutOfRangeException(nameof(epsilon));
                }

                return {{conditions}};
            }
            """;
    }

    private static string EmitToString(VectorModel model)
    {
        var typeName = model.Symbol.Name;
        var coordinates = string.Join(", ", model.Coordinates.Select(coordinate => $"{{{coordinate.Name}}}"));

        return "/// <summary>Formats the vector type and coordinates in axis order.</summary>\n" + $"""public override string ToString() => $"{typeName}({coordinates})";""";
    }
}
