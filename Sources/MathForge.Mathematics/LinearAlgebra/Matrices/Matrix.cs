using System.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.LinearAlgebra.Matrices;

/// <summary>A dense, mutable matrix stored in row-major order.</summary>
public sealed class Matrix<T> where T : INumber<T>
{
    private readonly T[] _elements;

    /// <summary>Gets the number of matrix rows.</summary>
    public int Rows { get; }
    /// <summary>Gets the number of matrix columns.</summary>
    public int Columns { get; }

    /// <summary>Allocates a matrix with the specified row and column counts.</summary>
    /// <param name="rows">Number of matrix rows.</param>
    /// <param name="columns">Number of matrix columns.</param>
    public Matrix(int rows, int columns)
    {
        MathGuard.ThrowIfNegativeOrZero(rows);
        MathGuard.ThrowIfNegativeOrZero(columns);

        Rows = rows;
        Columns = columns;
        _elements = new T[checked(rows * columns)];
        Array.Fill(_elements, T.Zero);
    }

    /// <summary>Copies row-major elements into a new matrix.</summary>
    public Matrix(int rows, int columns, ReadOnlySpan<T> elements) : this(rows, columns)
    {
        MathGuard.ThrowIfLengthMismatch(elements, _elements.Length, MathGuardExceptionKind.Argument, nameof(elements), "Element count must equal rows times columns.");

        elements.CopyTo(_elements);
    }

    /// <summary>Gets or sets the element at the zero-based row and column.</summary>
    /// <param name="row">Zero-based row index.</param>
    /// <param name="column">Zero-based column index.</param>
    public T this[int row, int column]
    {
        get => _elements[GetIndex(row, column)];
        set => _elements[GetIndex(row, column)] = value;
    }

    /// <summary>Returns a writable row-major view of the matrix storage.</summary>
    public Span<T> AsSpan() => _elements;

    /// <summary>Returns a writable view of the selected row without copying the elements.</summary>
    /// <param name="row">Zero-based row index.</param>
    public Span<T> GetRowSpan(int row)
    {
        MathGuard.ThrowIfNegative(row);
        MathGuard.ThrowIfGreaterThanOrEqual(row, Rows);

        return _elements.AsSpan(row * Columns, Columns);
    }

    /// <summary>Creates an independent copy of the stored values.</summary>
    public Matrix<T> Clone() => new(Rows, Columns, _elements);

    /// <summary>Creates a square matrix with ones on its main diagonal and zeros elsewhere.</summary>
    public static Matrix<T> Identity(int size)
    {
        var result = new Matrix<T>(size, size);
       
        for (var index = 0; index < size; index++)
            result[index, index] = T.One;

        return result;
    }

    /// <summary>Returns a copy with rows and columns exchanged.</summary>
    public Matrix<T> Transpose()
    {
        var result = new Matrix<T>(Columns, Rows);
       
        for (var row = 0; row < Rows; row++)
        for (var column = 0; column < Columns; column++)
            result[column, row] = this[row, column];

        return result;
    }

    /// <summary>Returns the matrix product of the operands in the given order.</summary>
    public T[] Multiply(ReadOnlySpan<T> vector)
    {
        MathGuard.ThrowIfLengthMismatch(vector, Columns, MathGuardExceptionKind.Argument, nameof(vector), "Vector length must match the column count.");

        var result = new T[Rows];
       
        for (var row = 0; row < Rows; row++)
        {
            var entries = GetRowSpan(row);
            var sum = T.Zero;
           
            for (var column = 0; column < Columns; column++)
                sum += entries[column] * vector[column];

            result[row] = sum;
        }

        return result;
    }

    /// <summary>Adds the two operands.</summary>
    public static Matrix<T> operator +(Matrix<T> left, Matrix<T> right)
    {
        RequireSameShape(left, right);
        
        var result = new Matrix<T>(left.Rows, left.Columns);
        
        for (var index = 0; index < result._elements.Length; index++)
            result._elements[index] = left._elements[index] + right._elements[index];

        return result;
    }

    /// <summary>Subtracts the right operand from the left.</summary>
    public static Matrix<T> operator -(Matrix<T> left, Matrix<T> right)
    {
        RequireSameShape(left, right);
        
        var result = new Matrix<T>(left.Rows, left.Columns);
        
        for (var index = 0; index < result._elements.Length; index++)
            result._elements[index] = left._elements[index] - right._elements[index];

        return result;
    }

    /// <summary>Multiplies the operands in the given order, applying scalar factors to every entry.</summary>
    public static Matrix<T> operator *(Matrix<T> matrix, T scalar)
    {
        MathGuard.ThrowIfNull(matrix);
        var result = new Matrix<T>(matrix.Rows, matrix.Columns);
        for (var index = 0; index < result._elements.Length; index++)
            result._elements[index] = matrix._elements[index] * scalar;

        return result;
    }

    /// <summary>Multiplies the operands in the given order, applying scalar factors to every entry.</summary>
    public static Matrix<T> operator *(Matrix<T> left, Matrix<T> right)
    {
        MathGuard.ThrowIfNull(left);
        MathGuard.ThrowIfNull(right);
        
        MathGuard.ThrowIfNotEquals(left.Columns, right.Rows, MathGuardExceptionKind.Argument, nameof(right), "Left columns must match right rows.");

        var result = new Matrix<T>(left.Rows, right.Columns);
       
        for (var row = 0; row < left.Rows; row++)
        {
            var output = result.GetRowSpan(row);
            
            for (var index = 0; index < left.Columns; index++)
            {
                var value = left[row, index];
                var entries = right.GetRowSpan(index);
                
                for (var column = 0; column < right.Columns; column++)
                    output[column] += value * entries[column];
            }
        }

        return result;
    }

    private static void RequireSameShape(Matrix<T> left, Matrix<T> right)
    {
        MathGuard.ThrowIfNull(left);
        MathGuard.ThrowIfNull(right);
       
        MathGuard.ThrowIfDimensionsMismatch((right.Rows, right.Columns), (left.Rows, left.Columns), nameof(right), "Matrix dimensions must match.");
    }

    private int GetIndex(int row, int column)
    {
        MathGuard.ThrowIfNegative(row);
        MathGuard.ThrowIfNegative(column);
        
        MathGuard.ThrowIfGreaterThanOrEqual(row, Rows);
        MathGuard.ThrowIfGreaterThanOrEqual(column, Columns);
       
        return row * Columns + column;
    }
}
