using MathForge.SourceGenerators.Utilities;
using MathForge.SourceGenerators.Vectors.Entities;
using MathForge.SourceGenerators.Vectors.Enums;

namespace MathForge.SourceGenerators.Vectors.Emitters;

internal sealed class VectorMathEmitter
{
    public string Emit(VectorModel model, VectorTypeRegistry registry)
    {
        if (model.IsGeneric)
            return EmitGenericMath(model);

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

    private static string EmitGenericMath(VectorModel model)
    {
        var typeName = GeneratorUtils.GetTypeName(model.Symbol);
        var scalar = GeneratorUtils.GetTypeName(model.ScalarType);
        var resultScalar = scalar == "TResult" ? "TOutput" : "TResult";
        var resultVector = $"{model.Symbol.Name}<{resultScalar}>";
        var numericConstraint = $"where {resultScalar} : global::System.Numerics.INumber<{resultScalar}>";
        var floatConstraint = $"where {resultScalar} : global::System.Numerics.IFloatingPointIeee754<{resultScalar}>";
        var coordinates = model.Coordinates.Select(c => c.Name).ToArray();
        string Sum(Func<string, string> term) => string.Join(" + ", coordinates.Select(term));
        string Args(Func<string, string> term) => string.Join(", ", coordinates.Select(term));
        string Hypot(IEnumerable<string> values) => values.Aggregate((left, right) => $"{resultScalar}.Hypot({left}, {right})");
        var length = Hypot(coordinates.Select(c => $"{resultScalar}.Abs({resultScalar}.CreateChecked({c}))"));
        var distance = Hypot(coordinates.Select(c => $"{resultScalar}.Abs({resultScalar}.CreateChecked(a.{c}) - {resultScalar}.CreateChecked(b.{c}))"));
        var resultDot = Sum(c => $"({resultScalar}.CreateChecked(a.{c}) * {resultScalar}.CreateChecked(b.{c}))");
        var members = new List<string>
        {
            $"/// <summary>Computes the sum of the products of corresponding coordinates.</summary>\npublic static {scalar} Dot({typeName} a, {typeName} b) => {Sum(c => $"(a.{c} * b.{c})")};",
            $"/// <summary>Computes the dot product in the requested numeric type.</summary>\npublic static {resultScalar} Dot<{resultScalar}>({typeName} a, {typeName} b) {numericConstraint} => {resultDot};",
            $"/// <summary>Gets the sum of squared coordinates without taking a square root.</summary>\npublic {scalar} LengthSquared => Dot(this, this);",
            $"/// <summary>Computes the Euclidean norm in the requested floating-point type.</summary>\npublic {resultScalar} Length<{resultScalar}>() {floatConstraint} => {length};",
            $"/// <summary>Computes the squared Euclidean distance between two points.</summary>\npublic static {scalar} DistanceSquared({typeName} a, {typeName} b) => (a - b).LengthSquared;",
            $"/// <summary>Computes the Euclidean distance in the requested floating-point type.</summary>\npublic static {resultScalar} Distance<{resultScalar}>({typeName} a, {typeName} b) {floatConstraint} => {distance};",
            $"/// <summary>Selects the smaller value on each axis.</summary>\npublic static {typeName} Min({typeName} a, {typeName} b) => new({Args(c => $"{scalar}.Min(a.{c}, b.{c})")});",
            $"/// <summary>Selects the larger value on each axis.</summary>\npublic static {typeName} Max({typeName} a, {typeName} b) => new({Args(c => $"{scalar}.Max(a.{c}, b.{c})")});"
        };

        if (model.Dimension == 2)
            members.Add($"/// <summary>Computes the signed two-dimensional determinant of the input vectors.</summary>\npublic static {scalar} Cross({typeName} a, {typeName} b) => a.X * b.Y - a.Y * b.X;");
        else if (model.Dimension == 3)
            members.Add($"/// <summary>Computes the signed two-dimensional determinant of the input vectors.</summary>\npublic static {typeName} Cross({typeName} a, {typeName} b) => new(a.Y * b.Z - a.Z * b.Y, a.Z * b.X - a.X * b.Z, a.X * b.Y - a.Y * b.X);");

        foreach (var mode in new[] { "Checked", "Saturating", "Truncating" })
            members.Add($"/// <summary>Converts each coordinate using Create{mode} on the destination type.</summary>\npublic {resultVector} Convert{mode}<{resultScalar}>() {numericConstraint} => new({Args(c => $"{resultScalar}.Create{mode}({c})")});");

        var converted = string.Join("\n", coordinates.Select(c => $"    var {c.ToLowerInvariant()} = {resultScalar}.CreateChecked(value.{c});"));
        var invalid = string.Join(" || ", coordinates.Select(c => $"!{resultScalar}.IsFinite({c.ToLowerInvariant()})"));
        var scale = coordinates.Select(c => $"{resultScalar}.Abs({c.ToLowerInvariant()})").Aggregate((left, right) => $"{resultScalar}.Max({left}, {right})");
        var scaled = string.Join("\n", coordinates.Select(c => $"    {c.ToLowerInvariant()} /= scale;"));
        var norm = Hypot(coordinates.Select(c => c.ToLowerInvariant()));
        var normalized = Args(c => $"{c.ToLowerInvariant()} / length");
        var nan = Args(_ => $"{resultScalar}.NaN");
        var zero = Args(_ => $"{resultScalar}.Zero");
        var invalidSource = string.Join(" || ", coordinates.Select(c => $"!{resultScalar}.IsFinite({resultScalar}.CreateChecked(value.{c}))"));
        members.Add($$"""
            /// <summary>Returns the unit direction, zero for a zero vector, or NaN coordinates for nonfinite input.</summary>
            public {{resultVector}} Normalize<{{resultScalar}}>() {{floatConstraint}} => Normalize<{{resultScalar}}>(this);

            /// <summary>Returns the unit direction, zero for a zero vector, or NaN coordinates for nonfinite input.</summary>
            public static {{resultVector}} Normalize<{{resultScalar}}>({{typeName}} value) {{floatConstraint}}
            {
                if (TryNormalize(value, out {{resultVector}} result))
                    return result;

                return {{invalidSource}} ? new({{nan}}) : new({{zero}});
            }

            /// <summary>Writes the unit direction or returns false for a zero or nonfinite vector.</summary>
            public static bool TryNormalize<{{resultScalar}}>({{typeName}} value, out {{resultVector}} result) {{floatConstraint}}
            {
            {{converted}}
                if ({{invalid}})
                {
                    result = new({{zero}});
                    return false;
                }

                var scale = {{scale}};
                if (scale == {{resultScalar}}.Zero)
                {
                    result = new({{zero}});
                    return false;
                }

            {{scaled}}
                var length = {{norm}};
                result = new({{normalized}});
                return true;
            }
            """);

        var lerpArgs = Args(c => $"LerpComponent({resultScalar}.CreateChecked(a.{c}), {resultScalar}.CreateChecked(b.{c}), t)");
        members.Add($$"""
            /// <summary>Interpolates each coordinate at t, extrapolating outside [0, 1].</summary>
            public static {{resultVector}} Lerp<{{resultScalar}}>({{typeName}} a, {{typeName}} b, {{resultScalar}} t) {{floatConstraint}}
            {
                if (t == {{resultScalar}}.Zero)
                    return a.ConvertChecked<{{resultScalar}}>();
                if (t == {{resultScalar}}.One)
                    return b.ConvertChecked<{{resultScalar}}>();

                return new({{lerpArgs}});
            }

            private static {{resultScalar}} LerpComponent<{{resultScalar}}>({{resultScalar}} a, {{resultScalar}} b, {{resultScalar}} t) {{floatConstraint}}
            {
                if (!{{resultScalar}}.IsFinite(a) || !{{resultScalar}}.IsFinite(b) || !{{resultScalar}}.IsFinite(t))
                    return a + (b - a) * t;
                if (a == b)
                    return a;

                var result = (a <= {{resultScalar}}.Zero && b >= {{resultScalar}}.Zero) || (a >= {{resultScalar}}.Zero && b <= {{resultScalar}}.Zero)
                    ? ({{resultScalar}}.One - t) * a + t * b
                    : {{resultScalar}}.FusedMultiplyAdd(t, b - a, a);
                return t > {{resultScalar}}.Zero && t < {{resultScalar}}.One
                    ? {{resultScalar}}.Clamp(result, {{resultScalar}}.Min(a, b), {{resultScalar}}.Max(a, b))
                    : result;
            }
            """);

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
        
        return $"/// <summary>Computes the sum of the products of corresponding coordinates.</summary>\npublic static {resultType} Dot({typeName} a, {typeName} b) => {expression};";
    }

    private static string EmitLengthSquared(VectorModel model)
    {
        var lengthType = NumericTypeRules.GetLengthType(model);
        var expression = string.Join(" + ", model.Coordinates.Select(coordinate => $"(({lengthType}){coordinate.Name} * {coordinate.Name})"));

        return $"/// <summary>Gets the sum of squared coordinates without taking a square root.</summary>\npublic {lengthType} LengthSquared => {expression};";
    }

    private static string EmitLength(VectorModel model)
    {
        var lengthType = NumericTypeRules.GetLengthType(model);

        if (NumericTypeRules.GetKind(model.ScalarType) == NumericTypeKind.Decimal)
            return $"/// <summary>Gets the Euclidean norm of this vector.</summary>\npublic {lengthType} Length => (global::System.Decimal)global::System.Math.Sqrt((double)LengthSquared);";

        var coordinates = string.Join(", ", model.Coordinates.Select(coordinate => $"({lengthType}){coordinate.Name}"));
        var expression = model.Dimension == 1
            ? $"global::System.Math.Abs({coordinates})"
            : $"global::MathForge.LinearAlgebra.Vectors.Internal.VectorNorm.Length({coordinates})";
       
        return $"/// <summary>Gets the Euclidean norm of this vector.</summary>\npublic {lengthType} Length => {expression};";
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
            /// <summary>Computes the {{(squared ? "squared " : "")}}Euclidean distance between the points.</summary>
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

        return $"/// <summary>Applies {operation} independently to each pair of coordinates.</summary>\npublic static {typeName} {operation}({typeName} a, {typeName} b) => new({arguments});";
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
            /// <summary>Computes the right-handed cross product of the two vectors.</summary>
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
            /// <summary>Returns the unit direction, zero for a zero vector, or NaN coordinates for nonfinite input.</summary>
            public {{resultType}} Normalize() => Normalize(this);

            /// <summary>Returns the unit direction, zero for a zero vector, or NaN coordinates for nonfinite input.</summary>
            public static {{resultType}} Normalize({{sourceType}} value)
            {
                if (TryNormalize(value, out var result))
                    return result;

                return {{invalid}} ? new {{resultType}}({{nan}}) : default;
            }

            /// <summary>Writes the unit direction or returns false for a zero or nonfinite vector.</summary>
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
