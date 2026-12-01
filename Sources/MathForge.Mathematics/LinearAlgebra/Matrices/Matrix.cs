using System.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.LinearAlgebra.Matrices;

public sealed class Matrix<T>
	where T : INumber<T>
{
	private readonly T[] _elements;

	public int Rows { get; }
	public int Columns { get; }

	public Matrix(int rows, int columns)
	{
		MathArgumentException.ThrowIfNegativeOrZero(rows);
		MathArgumentException.ThrowIfNegativeOrZero(columns);

		Rows = rows;
		Columns = columns;

		_elements = new T[checked(rows * columns)];

		Array.Fill(_elements, T.Zero);
	}

	public T this[int row, int column]
	{
		get => _elements[GetIndex(row, column)];
		set => _elements[GetIndex(row, column)] = value;
	}

	private int GetIndex(int row, int column)
	{
		MathArgumentException.ThrowIfNegative(row);
		MathArgumentException.ThrowIfNegative(column);

		MathArgumentException.ThrowIfGreaterThanOrEqual(row, Rows);
		MathArgumentException.ThrowIfGreaterThanOrEqual(column, Columns);

		return row * Columns + column;
	}
}