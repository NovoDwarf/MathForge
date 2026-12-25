using System.Reflection;
using MathForge.LinearAlgebra.Vectors;
using MathForge.SourceGenerators.Vectors;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace MathForge.Tests.SourceGenerators.Vectors;

public class VectorGenerator_Compilation_Tests
{
    [Fact]
    public void NamedAndGenericModelsCompileTogetherWithDifferentScalarParameterNames()
    {
        const string source = """
                              using System.Numerics;
                              using MathForge.Attributes;
                              using MathForge.LinearAlgebra.Vectors;

                              namespace ExternalVectors;

                              [Vector(2)]
                              public readonly partial record struct Generic2<T>(T X, T Y) where T : INumber<T>;

                              [Vector(3)]
                              public readonly partial record struct Generic3<TNumber>(TNumber X, TNumber Y, TNumber Z)
                                  where TNumber : INumber<TNumber>;

                              [Vector(2)]
                              public readonly partial record struct Named2(double X, double Y);

                              public static class Usage
                              {
                                  public static bool Run()
                                  {
                                      var vector = Generic2<int>.Create(3, 4);
                                      var (x, y) = vector;
                                      var converted = (Generic3<int>)vector;
                                      var named = (Named2)new Generic2<double>(1, 2);
                                      var roundtrip = (Generic2<double>)named;
                                      return x == 3 && y == 4 && converted.Z == 0 &&
                                          vector.Length<double>() == 5 && roundtrip.X == 1;
                                  }
                              }
                              """;

        const string attributeSource = """
            namespace MathForge.Attributes;
            [System.AttributeUsage(System.AttributeTargets.Struct)]
            internal sealed class VectorAttribute(int dimension) : System.Attribute { }
            """;
        
        var cancellationToken = TestContext.Current.CancellationToken;
        var options = new CSharpParseOptions(LanguageVersion.Preview);
        var assemblyPaths = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
            .Split(Path.PathSeparator)
            .Append(typeof(Vector2<int>).Assembly.Location)
            .Distinct(StringComparer.OrdinalIgnoreCase);
       
        var references = assemblyPaths.Select(path => MetadataReference.CreateFromFile(path));
        var compilation = CSharpCompilation.Create("VectorGeneratorCompilationTest", [CSharpSyntaxTree.ParseText(source, options, cancellationToken: cancellationToken), CSharpSyntaxTree.ParseText(attributeSource, options, cancellationToken: cancellationToken)], references, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        GeneratorDriver driver = CSharpGeneratorDriver.Create([new VectorGenerator().AsSourceGenerator()], parseOptions: options);

        driver.RunGeneratorsAndUpdateCompilation(compilation, out var output, out var diagnostics, cancellationToken);
        using var stream = new MemoryStream();
        var emitted = output.Emit(stream, cancellationToken: cancellationToken);
        
        Assert.DoesNotContain(diagnostics, diagnostic => diagnostic.Severity == DiagnosticSeverity.Error);
        Assert.True(emitted.Success, string.Join(Environment.NewLine, emitted.Diagnostics));
       
        var assembly = Assembly.Load(stream.ToArray());
        var result = assembly.GetType("ExternalVectors.Usage")!.GetMethod("Run")!.Invoke(null, null);
       
        Assert.Equal(true, result);
    }
}
