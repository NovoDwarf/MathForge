using System.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerics.Logarithmic;

/// <summary>
/// Provides matrix operations in the logarithmic semiring.
/// </summary>
/// <remarks>
/// Matrices are represented by contiguous row-major buffers.
/// Upper-triangular operations access only the diagonal
/// and elements above it.
/// </remarks>
public static class LogMatrix
{
	#region Initialization

	/// <summary>
	/// Initializes a logarithmic zero matrix.
	/// </summary>
	public static void SetZero<T>(Span<T> matrix) where T : IFloatingPointIeee754<T> 
		=> matrix.Fill(T.NegativeInfinity);

	/// <summary>
	/// Initializes a logarithmic identity matrix.
	/// </summary>
	public static void SetIdentity<T>(Span<T> matrix, int size) where T : IFloatingPointIeee754<T>
	{
		ValidateSize(matrix.Length, size);

		SetZero(matrix);

		for (var i = 0; i < size; i++)
			matrix[i * size + i] = T.Zero;
	}

	#endregion

	#region Addition

	/// <summary>
	/// Adds a logarithmically scaled upper-triangular matrix
	/// to the destination matrix.
	/// </summary>
	public static void AddScaledUpperTriangular<T>(Span<T> destination, ReadOnlySpan<T> source, T logScale, int size) where T : IFloatingPointIeee754<T>
	{
		ValidateSize(destination.Length, size);
		ValidateSize(source.Length, size);
	
		MathGuard.ThrowIfArgumentInvalid(source.Overlaps(destination, out var offset) && offset != 0, nameof(destination), "The destination may overlap the source only when both refer to the same matrix.");

		for (var i = 0; i < size; i++)
		{
			var row = i * size;

			for (var j = i; j < size; j++)
			{
				var index = row + j;

				destination[index] = LogMath.LogAddExp(destination[index], LogMultiply(source[index], logScale));
			}
		}
	}

	#endregion

	#region Multiplication

	/// <summary>
	/// Multiplies two upper-triangular logarithmic matrices.
	/// </summary>
	/// <remarks>
	/// The destination must not overlap either input matrix.
	/// </remarks>
	public static void MultiplyUpperTriangular<T>(ReadOnlySpan<T> left, ReadOnlySpan<T> right, Span<T> destination, int size) where T : IFloatingPointIeee754<T>
	{
		ValidateSize(left.Length, size);
		ValidateSize(right.Length, size);
		ValidateSize(destination.Length, size);

		MathGuard.ThrowIfTrue(left.Overlaps(destination), nameof(destination), "The destination must not overlap input matrices.");
		MathGuard.ThrowIfTrue(right.Overlaps(destination), nameof(destination), "The destination must not overlap input matrices.");

		for (var i = 0; i < size; i++)
		{
			var row = i * size;

			for (var j = i; j < size; j++)
			{
				var sum = T.NegativeInfinity;

				for (var k = i; k <= j; k++) 
					sum = LogMath.LogAddExp(sum, LogMultiply(left[row + k], right[k * size + j]));

				destination[row + j] = sum;
			}
		}
	}

	#endregion

	#region Normalization

	/// <summary>
	/// Normalizes the rows of an upper-triangular logarithmic
	/// matrix so that their exponentiated values sum to one.
	/// </summary>
	public static void NormalizeUpperTriangularRows<T>(Span<T> matrix, int size) where T : IFloatingPointIeee754<T>
	{
		ValidateSize(matrix.Length, size);

		for (var i = 0; i < size; i++)
		{
			var row = matrix.Slice(i * size + i, size - i);

			var logSum = LogMath.LogSumExp<T>(row);

			MathGuard.ThrowIfNotFinite(logSum, MathGuardExceptionKind.Arithmetic, null, "Unable to normalize the matrix row.");

			for (var j = 0; j < row.Length; j++)
				row[j] -= logSum;
		}
	}

	#endregion

	#region Internals

	private static T LogMultiply<T>(T left, T right) where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(left) || T.IsNaN(right))
			return T.NaN;
		
		return T.IsNegativeInfinity(left) || T.IsNegativeInfinity(right)
			? T.NegativeInfinity
			: left + right;
	}

	private static void ValidateSize(int length, int size)
	{
		MathGuard.ThrowIfNegativeOrZero(size);
		MathGuard.ThrowIfNotEquals(length, checked(size * size));
	}

	#endregion
}