using MathForge.SourceGenerators.Utilities;
using MathForge.SourceGenerators.Vectors.Entities;
using MathForge.SourceGenerators.Vectors.Enums;

namespace MathForge.SourceGenerators.Vectors.Emitters;

internal sealed class VectorMathEmitter
{
    public string Emit(VectorModel model, VectorTypeRegistry registry)
    {
        var members = new List<string>
        {
            EmitDot(model),
            EmitLengthSquared(model),
            EmitLength(model),
            EmitDistance(model, squared: true),
            EmitDistance(model, squared: false),
            EmitMin(model),
            EmitMax(model),
            EmitNormalize(model, registry)
        };

        var kind = NumericTypeRules.GetKind(model.ScalarType);

        if (model.Dimension == 3 && kind != NumericTypeKind.Byte)
            members.Add(EmitCross(model));

        if (kind is NumericTypeKind.Float32 or NumericTypeKind.Float64)
            members.Add(EmitLerp(model));

        return string.Join("\n\n", members);
    }

    private static string EmitDot(VectorModel model)
    {
        var typeName = GeneratorUtils.GetTypeName(model.Symbol);
        var resultType = NumericTypeRules.GetDotType(model);
        var kind = NumericTypeRules.GetKind(model.ScalarType);
        
        var products = model.Coordinates.Select(coordinate => kind switch
        {
            NumericTypeKind.Int32 or NumericTypeKind.Int64 => $"((global::System.Int128)a.{coordinate.Name} * b.{coordinate.Name})",
            NumericTypeKind.Float32 => $"((double)a.{coordinate.Name} * b.{coordinate.Name})",
            _ => $"(a.{coordinate.Name} * b.{coordinate.Name})"
        }).ToArray();
       
        var sum = string.Join(" + ", products);
        
        var expression = kind switch
        {
            NumericTypeKind.Int32 => $"checked((long)({sum}))",
            NumericTypeKind.Int64 when model.Dimension > 1 => $"global::MathForge.LinearAlgebra.Vectors.Internal.VectorDot.Sum({string.Join(", ", products)})",
            NumericTypeKind.Float32 => $"(float)({sum})",
            _ => sum
        };
        
        return $"public static {resultType} Dot({typeName} a, {typeName} b) => {expression};";
    }

    private static string EmitLengthSquared(VectorModel model)
    {
        var lengthType = NumericTypeRules.GetLengthType(model);
        var expression = string.Join(" + ", model.Coordinates.Select(coordinate => $"(({lengthType}){coordinate.Name} * {coordinate.Name})"));

        return $"public {lengthType} LengthSquared => {expression};";
    }

    private static string EmitLength(VectorModel model)
    {
        var lengthType = NumericTypeRules.GetLengthType(model);

        if (NumericTypeRules.GetKind(model.ScalarType) == NumericTypeKind.Decimal)
            return $"public {lengthType} Length => (global::System.Decimal)global::System.Math.Sqrt((double)LengthSquared);";

        var coordinates = string.Join(", ", model.Coordinates.Select(coordinate => $"({lengthType}){coordinate.Name}"));
        var expression = model.Dimension == 1
            ? $"global::System.Math.Abs({coordinates})"
            : $"global::MathForge.LinearAlgebra.Vectors.Internal.VectorNorm.Length({coordinates})";
       
        return $"public {lengthType} Length => {expression};";
    }

    private static string EmitDistance(VectorModel model, bool squared)
    {
        var typeName = GeneratorUtils.GetTypeName(model.Symbol);
        var lengthType = NumericTypeRules.GetLengthType(model);
        var name = squared ? "DistanceSquared" : "Distance";

        var differences = string.Join("\n", GetDistanceDifferences(model)
            .Select((difference, index) => $"    var delta{index} = {difference};"));

        var sum = string.Join(" + ", Enumerable.Range(0, model.Dimension)
            .Select(index => $"delta{index} * delta{index}"));

        var coordinates = string.Join(", ", Enumerable.Range(0, model.Dimension).Select(index => $"delta{index}"));
      
        var result = squared
            ? sum
            : NumericTypeRules.GetKind(model.ScalarType) == NumericTypeKind.Decimal
                ? $"global::System.Math.Sqrt((double)({sum}))"
                : model.Dimension == 1
                    ? $"global::System.Math.Abs({coordinates})"
                    : $"global::MathForge.LinearAlgebra.Vectors.Internal.VectorNorm.Length({coordinates})";

        return $$"""
            public static {{lengthType}} {{name}}({{typeName}} a, {{typeName}} b)
            {
            {{differences}}
                return ({{lengthType}})({{result}});
            }
            """;
    }

    private static IEnumerable<string> GetDistanceDifferences(VectorModel model)
    {
        var kind = NumericTypeRules.GetKind(model.ScalarType);

        return model.Coordinates.Select(coordinate => kind switch
        {
            NumericTypeKind.Int64 => $"(double)((decimal)a.{coordinate.Name} - b.{coordinate.Name})",
            NumericTypeKind.Decimal => $"a.{coordinate.Name} - b.{coordinate.Name}",
            _ => $"(double)a.{coordinate.Name} - b.{coordinate.Name}"
        });
    }

    private static string EmitMin(VectorModel model) 
        => EmitComponentwise(model, "Min");

    private static string EmitMax(VectorModel model) 
        => EmitComponentwise(model, "Max");

    private static string EmitComponentwise(VectorModel model, string operation)
    {
        var typeName = GeneratorUtils.GetTypeName(model.Symbol);
        var arguments = string.Join(",\n        ", Enumerable.Range(0, model.Dimension).Select(i => $"global::System.Math.{operation}(a.{model.Coordinates[i].Name}, b.{model.Coordinates[i].Name})"));

        return $"public static {typeName} {operation}({typeName} a, {typeName} b) => new({arguments});";
    }

    private static string EmitCross(VectorModel model)
    {
        var typeName = GeneratorUtils.GetTypeName(model.Symbol);
        var scalarType = GeneratorUtils.GetTypeName(model.ScalarType);
        var kind = NumericTypeRules.GetKind(model.ScalarType);
        var x = EmitCrossComponent(kind, scalarType, "Y", "Z");
        var y = EmitCrossComponent(kind, scalarType, "Z", "X");
        var z = EmitCrossComponent(kind, scalarType, "X", "Y");

        return $"""
            public static {typeName} Cross({typeName} a, {typeName} b)
                => new(
                    {x},
                    {y},
                    {z});
            """;
    }

    private static string EmitCrossComponent(NumericTypeKind kind, string scalarType, string first, string second)
    {
        return kind switch
        {
            NumericTypeKind.Int32 or NumericTypeKind.Int64 => $"checked(({scalarType})((global::System.Int128)a.{first} * b.{second} - (global::System.Int128)a.{second} * b.{first}))",
            NumericTypeKind.Float32 => $"(float)((double)a.{first} * b.{second} - (double)a.{second} * b.{first})",
            _ => $"a.{first} * b.{second} - a.{second} * b.{first}"
        };
    }

    private static string EmitNormalize(VectorModel model, VectorTypeRegistry registry)
    {
        var resultKind = NumericTypeRules.GetNormalizeKind(model);
        if (!registry.TryGet(model.Dimension, resultKind, out var resultVector))
            return string.Empty;

        var sourceType = GeneratorUtils.GetTypeName(model.Symbol);
        var resultType = GeneratorUtils.GetTypeName(resultVector.Symbol);
        var scalarType = NumericTypeRules.GetTypeName(resultKind);
        var coordinates = model.Coordinates.Select(coordinate => $"(double)value.{coordinate.Name}").ToList();
        while (coordinates.Count < 4)
            coordinates.Add("0d");

        var arguments = string.Join(", ", coordinates);
        var components = string.Join(", ", model.Coordinates.Select(coordinate => $"({scalarType})normalized.{coordinate.Name}"));
        var invalid = string.Join(" || ", model.Coordinates.Select(coordinate => $"!global::System.Double.IsFinite((double)value.{coordinate.Name})"));
        var nan = string.Join(", ", model.Coordinates.Select(_ => $"{scalarType}.NaN"));

        return $$"""
            public {{resultType}} Normalize() => Normalize(this);

            public static {{resultType}} Normalize({{sourceType}} value)
            {
                if (TryNormalize(value, out var result))
                    return result;

                return {{invalid}} ? new {{resultType}}({{nan}}) : default;
            }

            public static bool TryNormalize({{sourceType}} value, out {{resultType}} result)
            {
                if (!global::MathForge.LinearAlgebra.Vectors.Internal.VectorNormalization.TryNormalize({{arguments}}, out var normalized))
                {
                    result = default;
                    return false;
                }

                result = new {{resultType}}({{components}});
                return true;
            }
            """;
    }

    private static string EmitLerp(VectorModel model)
    {
        var typeName = GeneratorUtils.GetTypeName(model.Symbol);
        var scalarType = GeneratorUtils.GetTypeName(model.ScalarType);
        var coordinates = string.Join(",\n        ", model.Coordinates.Select(coordinate =>
            $"global::MathForge.LinearAlgebra.Vectors.Internal.VectorInterpolation.Lerp(a.{coordinate.Name}, b.{coordinate.Name}, t)"));

        return $$"""
            /// <summary>Interpolates or extrapolates without clamping the parameter.</summary>
            /// <remarks>
            /// At zero and one the corresponding input is returned unchanged. For other
            /// non-finite inputs, each coordinate uses IEEE arithmetic for a + (b - a) * t.
            /// Finite results are subject to floating-point rounding and range limits.
            /// </remarks>
            public static {{typeName}} Lerp({{typeName}} a, {{typeName}} b, {{scalarType}} t)
            {
                if (t == 0)
                    return a;
                if (t == 1)
                    return b;

                return new {{typeName}}(
                    {{coordinates}});
            }
            """;
    }

}
