using MathForge.LinearAlgebra.Matrices;
using Xunit;

namespace MathForge.Tests.Mathematics.LinearAlgebra.Matrices;

public class Matrix_Arithmetic_Tests
{
    private static readonly int[] expected = [58, 64, 139, 154];
    private static readonly int[] expectedArray = [1, 2, 3, 4, 5, 6];

    [Fact]
    public void Multiply_CombinesRowsAndColumns_WhenMatricesAreRectangular()
    {
        var left = new Matrix<int>(2, 3, [1, 2, 3, 4, 5, 6]);
        var right = new Matrix<int>(3, 2, [7, 8, 9, 10, 11, 12]);

        var result = left * right;

        Assert.Equal(2, result.Rows);
        Assert.Equal(2, result.Columns);
        Assert.Equal(expected, result.AsSpan().ToArray());
        Assert.Equal(expectedArray, left.AsSpan().ToArray());
    }

    private static readonly int[] expectedArray0 = [4, 13];

    [Fact]
    public void Multiply_UsesColumnCount_WhenOperandIsVector()
    {
        var matrix = new Matrix<int>(2, 3, [1, 2, 3, 4, 5, 6]);

        var result = matrix.Multiply([2, 1, 0]);

        Assert.Equal(expectedArray0, result);
    }

    private static readonly int[] expectedArray1 = [2, 4, 6, 8];

    [Fact]
    public void Arithmetic_PreservesElements_WhenUsingIdentity()
    {
        var left = new Matrix<int>(2, 2, [1, 2, 3, 4]);
        var right = new Matrix<int>(2, 2, [5, 6, 7, 8]);

        var result = ((left + right) - right) * 2 * Matrix<int>.Identity(2);

        Assert.Equal(expectedArray1, result.AsSpan().ToArray());
    }

    [Fact]
    public void Multiply_RejectsOperands_WhenDimensionsAreIncompatible()
    {
        var left = new Matrix<int>(2, 3);
        var right = new Matrix<int>(2, 2);

        var add = Record.Exception(() => left + right);
        var subtract = Record.Exception(() => left - right);
        var multiply = Record.Exception(() => left * right);

        Assert.IsType<ArgumentException>(add);
        Assert.IsType<ArgumentException>(subtract);
        Assert.IsType<ArgumentException>(multiply);
    }
}
