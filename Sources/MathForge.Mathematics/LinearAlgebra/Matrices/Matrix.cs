using System.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.LinearAlgebra.Matrices;

/// <summary>A dense, mutable matrix stored in row-major order.</summary>
public sealed class Matrix<T> where T : INumber<T>
{
    private readonly T[] _elements;

    public int Rows { get; }
    public int Columns { get; }

    public Matrix(int rows, int columns)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(rows);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(columns);

        Rows = rows;
        Columns = columns;
        _elements = new T[checked(rows * columns)];
        Array.Fill(_elements, T.Zero);
    }

    public Matrix(int rows, int columns, ReadOnlySpan<T> elements) : this(rows, columns)
    {
        if (elements.Length != _elements.Length)
            throw new ArgumentException("Element count must equal rows times columns.", nameof(elements));

        elements.CopyTo(_elements);
    }

    public T this[int row, int column]
    {
        get => _elements[GetIndex(row, column)];
        set => _elements[GetIndex(row, column)] = value;
    }

    public Span<T> AsSpan() => _elements;

    public Span<T> GetRowSpan(int row)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(row);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(row, Rows);

        return _elements.AsSpan(row * Columns, Columns);
    }

    public Matrix<T> Clone() => new(Rows, Columns, _elements);

    public static Matrix<T> Identity(int size)
    {
        var result = new Matrix<T>(size, size);
       
        for (var index = 0; index < size; index++)
            result[index, index] = T.One;

        return result;
    }

    public Matrix<T> Transpose()
    {
        var result = new Matrix<T>(Columns, Rows);
       
        for (var row = 0; row < Rows; row++)
        for (var column = 0; column < Columns; column++)
            result[column, row] = this[row, column];

        return result;
    }

    public T[] Multiply(ReadOnlySpan<T> vector)
    {
        if (vector.Length != Columns)
            throw new ArgumentException("Vector length must match the column count.", nameof(vector));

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

    public static Matrix<T> operator +(Matrix<T> left, Matrix<T> right)
    {
        RequireSameShape(left, right);
        
        var result = new Matrix<T>(left.Rows, left.Columns);
        
        for (var index = 0; index < result._elements.Length; index++)
            result._elements[index] = left._elements[index] + right._elements[index];

        return result;
    }

    public static Matrix<T> operator -(Matrix<T> left, Matrix<T> right)
    {
        RequireSameShape(left, right);
        
        var result = new Matrix<T>(left.Rows, left.Columns);
        
        for (var index = 0; index < result._elements.Length; index++)
            result._elements[index] = left._elements[index] - right._elements[index];

        return result;
    }

    public static Matrix<T> operator *(Matrix<T> matrix, T scalar)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        var result = new Matrix<T>(matrix.Rows, matrix.Columns);
        for (var index = 0; index < result._elements.Length; index++)
            result._elements[index] = matrix._elements[index] * scalar;

        return result;
    }

    public static Matrix<T> operator *(Matrix<T> left, Matrix<T> right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        
        if (left.Columns != right.Rows)
            throw new ArgumentException("Left columns must match right rows.", nameof(right));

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
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
       
        if (left.Rows != right.Rows || left.Columns != right.Columns)
            throw new ArgumentException("Matrix dimensions must match.", nameof(right));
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
