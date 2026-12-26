using MathForge.LinearAlgebra.Matrices;
using Xunit;

namespace MathForge.Tests.Mathematics.LinearAlgebra.Matrices;

public class Matrix_Storage_Tests
{
    private static readonly int[] expected = [1, 4, 2, 5, 3, 6];
    
    [Fact]
    public void Matrix_CopiesInputAndIsolatesClone_WhenCreatedFromArray()
    {
        int[] values = [1, 2, 3, 4, 5, 6];
        var matrix = new Matrix<int>(2, 3, values);
        var clone = matrix.Clone();

        values[0] = 100;
        clone.GetRowSpan(1)[1] = 200;

        Assert.Equal(1, matrix[0, 0]);
        Assert.Equal(5, matrix[1, 1]);
        Assert.Equal(200, clone[1, 1]);
    }


    [Fact]
    public void Transpose_SwapsAxes_WhenAppliedToMatrix()
    {
        var matrix = new Matrix<int>(2, 3, [1, 2, 3, 4, 5, 6]);

        var transpose = matrix.Transpose();

        Assert.Equal(3, transpose.Rows);
        Assert.Equal(2, transpose.Columns);
        Assert.Equal(expected, transpose.AsSpan().ToArray());
    }

    [Fact]
    public void Matrix_RejectsAccessOrConstruction_WhenIndexOrShapeIsInvalid()
    {
        var matrix = new Matrix<int>(2, 3);

        var shape = Record.Exception(() => new Matrix<int>(0, 3));
        var count = Record.Exception(() => new Matrix<int>(2, 3, [1]));
        var index = Record.Exception(() => matrix[0, 3]);

        Assert.IsType<ArgumentOutOfRangeException>(shape);
        Assert.IsType<ArgumentException>(count);
        Assert.IsType<ArgumentOutOfRangeException>(index);
    }
}
