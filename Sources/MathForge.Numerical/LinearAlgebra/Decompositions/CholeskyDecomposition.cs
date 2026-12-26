using System.Numerics;
using MathForge.LinearAlgebra.Matrices;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerical.LinearAlgebra.Decompositions;

/// <summary>Cholesky factorization A = L L^T for finite symmetric positive definite matrices.</summary>
/// <remarks>The input must be exactly symmetric and is never mutated.</remarks>
public sealed class CholeskyDecomposition<T> where T : IFloatingPointIeee754<T>
{
    private readonly Matrix<T> _lower;


    private CholeskyDecomposition(Matrix<T> lower)
    {
        _lower = lower;
    }
    
    /// <summary>Gets the order of the square matrix being factored.</summary>
    public int Size => _lower.Rows;
    
    /// <summary>Factors a symmetric positive-definite matrix into a lower triangular factor and its transpose.</summary>
    public static CholeskyDecomposition<T> Factor(Matrix<T> matrix)
    {
        MathGuard.ThrowIfNull(matrix);
        MathGuard.ThrowIfNotEquals(matrix.Rows, matrix.Columns, MathGuardExceptionKind.Argument, nameof(matrix), "Cholesky factorization requires a square matrix.");
        MathGuard.ThrowIfAnyNotFinite(matrix.AsSpan(), MathGuardExceptionKind.Argument, nameof(matrix), "Matrix elements must be finite.");

        var size = matrix.Rows;
        var lower = new Matrix<T>(size, size);
        
        for (var row = 0; row < size; row++)
        for (var column = 0; column <= row; column++)
        {
            MathGuard.ThrowIfNotEquals(matrix[row, column], matrix[column, row], MathGuardExceptionKind.Argument, nameof(matrix), "Matrix must be symmetric.");
   
            var value = matrix[row, column];
            
            for (var index = 0; index < column; index++)
                value = T.FusedMultiplyAdd(-lower[row, index], lower[column, index], value);

            if (row == column)
            {
                MathGuard.ThrowIfNegativeOrZero(value, MathGuardExceptionKind.Arithmetic, null, "Matrix must be positive definite.");
                value = T.Sqrt(value);
            }
            else
            {
                value /= lower[column, column];
            }

            MathGuard.ThrowIfNotFinite(value, MathGuardExceptionKind.Arithmetic, null, "Cholesky factorization exceeded the numeric range.");
       
            lower[row, column] = value;
        }

        return new CholeskyDecomposition<T>(lower);
    }

    /// <summary>Returns the lower triangular factor.</summary>
    public Matrix<T> Lower() => _lower.Clone();

    /// <summary>Computes the determinant of the original matrix from its factors.</summary>
    public T Determinant()
    {
        var result = T.One;
       
        for (var index = 0; index < Size; index++)
            result *= _lower[index, index];

        return result * result;
    }

    /// <summary>
    /// Solves A x = b using forward and backward substitution.
    /// </summary>
    public T[] Solve(ReadOnlySpan<T> rightHandSide)
    {
        MathGuard.ThrowIfLengthMismatch(rightHandSide, Size, MathGuardExceptionKind.Argument, nameof(rightHandSide), "Right-hand side length must equal matrix size.");
      
        var result = new T[Size];
       
        for (var row = 0; row < Size; row++)
        {
            var value = rightHandSide[row];
          
            MathGuard.ThrowIfNotFinite(value, MathGuardExceptionKind.Argument, nameof(rightHandSide), "Right-hand side must be finite.");
            
            for (var column = 0; column < row; column++)
                value = T.FusedMultiplyAdd(-_lower[row, column], result[column], value);

            result[row] = value / _lower[row, row];
        }

        for (var row = Size - 1; row >= 0; row--)
        {
            var value = result[row];
            
            for (var column = row + 1; column < Size; column++)
                value = T.FusedMultiplyAdd(-_lower[column, row], result[column], value);

            result[row] = value / _lower[row, row];
           
            MathGuard.ThrowIfNotFinite(result[row], MathGuardExceptionKind.Arithmetic, nameof(result), "Solution exceeded the numeric range.");
        }

        return result;
    }
}
