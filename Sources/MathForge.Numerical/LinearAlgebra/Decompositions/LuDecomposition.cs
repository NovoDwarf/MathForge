using System.Numerics;
using MathForge.LinearAlgebra.Matrices;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerical.LinearAlgebra.Decompositions;

/// <summary>LU factorization with partial pivoting: P A = L U.</summary>
/// <remarks>The input is copied. A zero pivot is singular; near-singular matrices may be ill-conditioned.</remarks>
public sealed class LuDecomposition<T> where T : IFloatingPointIeee754<T>
{
    private readonly Matrix<T> _factors;
    private readonly int[] _permutation;
    private readonly bool _oddPermutation;
    
    private LuDecomposition(Matrix<T> factors, int[] permutation, bool oddPermutation)
    {
        _factors = factors;
        _permutation = permutation;
        _oddPermutation = oddPermutation;
    }
    
    /// <summary>Gets the order of the square matrix being factored.</summary>
    public int Size => _factors.Rows;

    /// <summary>
    /// Row i of P A is row Permutation[i] of A.
    /// </summary>
    public ReadOnlySpan<int> Permutation => _permutation;

    /// <summary>Factors a square matrix into lower and upper triangular factors with row pivoting.</summary>
    public static LuDecomposition<T> Factor(Matrix<T> matrix)
    {
        MathGuard.ThrowIfNull(matrix);
        MathGuard.ThrowIfNotEquals(matrix.Rows, matrix.Columns, MathGuardExceptionKind.Argument, nameof(matrix), "LU factorization requires a square matrix.");
        MathGuard.ThrowIfAnyNotFinite(matrix.AsSpan(), MathGuardExceptionKind.Argument, nameof(matrix), "Matrix elements must be finite.");
        
        var factors = matrix.Clone();
        var size = factors.Rows;
        var permutation = Enumerable.Range(0, size).ToArray();
        var oddPermutation = false;

        for (var column = 0; column < size; column++)
        {
            var pivotRow = column;
            var pivotMagnitude = T.Abs(factors[column, column]);
           
            for (var row = column + 1; row < size; row++)
            {
                var magnitude = T.Abs(factors[row, column]);
               
                if (NumericUtils.LessThanOrEqual(magnitude, pivotMagnitude))
                    continue;
                
                pivotRow = row;
                pivotMagnitude = magnitude;
            }

            MathGuard.ThrowIfZero(pivotMagnitude, MathGuardExceptionKind.Arithmetic, null, "The matrix is singular.");

            if (pivotRow != column)
            {
                for (var index = 0; index < size; index++)
                    (factors[column, index], factors[pivotRow, index]) = (factors[pivotRow, index], factors[column, index]);

                (permutation[column], permutation[pivotRow]) = (permutation[pivotRow], permutation[column]);
               
                oddPermutation = !oddPermutation;
            }

            for (var row = column + 1; row < size; row++)
            {
                var multiplier = factors[row, column] / factors[column, column];
                factors[row, column] = multiplier;
               
                for (var index = column + 1; index < size; index++)
                {
                    var value = T.FusedMultiplyAdd(-multiplier, factors[column, index], factors[row, index]);
                   
                    MathGuard.ThrowIfNotFinite(value, MathGuardExceptionKind.Arithmetic, null, "LU factorization exceeded the numeric range.");
              
                    factors[row, index] = value;
                }
            }
        }

        return new LuDecomposition<T>(factors, permutation, oddPermutation);
    }

    /// <summary>Returns the lower triangular factor.</summary>
    public Matrix<T> Lower()
    {
        var result = Matrix<T>.Identity(Size);
       
        for (var row = 1; row < Size; row++)
        for (var column = 0; column < row; column++)
            result[row, column] = _factors[row, column];

        return result;
    }

    /// <summary>Returns the upper triangular factor.</summary>
    public Matrix<T> Upper()
    {
        var result = new Matrix<T>(Size, Size);
       
        for (var row = 0; row < Size; row++)
        for (var column = row; column < Size; column++)
            result[row, column] = _factors[row, column];

        return result;
    }

    /// <summary>Computes the determinant of the original matrix from its factors.</summary>
    public T Determinant()
    {
        var result = _oddPermutation ? -T.One : T.One;
       
        for (var index = 0; index < Size; index++)
            result *= _factors[index, index];

        return result;
    }

    /// <summary>
    /// Solves A x = b using the existing factors.
    /// </summary>
    public T[] Solve(ReadOnlySpan<T> rightHandSide)
    {
        MathGuard.ThrowIfLengthMismatch(rightHandSide, Size, MathGuardExceptionKind.Argument, nameof(rightHandSide), "Right-hand side length must equal matrix size.");

        var result = new T[Size];
        
        for (var row = 0; row < Size; row++)
        {
            var value = rightHandSide[_permutation[row]];

            MathGuard.ThrowIfNotFinite(value, MathGuardExceptionKind.Argument, nameof(rightHandSide), "Right-hand side must be finite.");

            for (var column = 0; column < row; column++)
                value = T.FusedMultiplyAdd(-_factors[row, column], result[column], value);

            result[row] = value;
        }

        for (var row = Size - 1; row >= 0; row--)
        {
            var value = result[row];
            
            for (var column = row + 1; column < Size; column++)
                value = T.FusedMultiplyAdd(-_factors[row, column], result[column], value);

            result[row] = value / _factors[row, row];
           
            MathGuard.ThrowIfNotFinite(result[row], MathGuardExceptionKind.Arithmetic, null, "Solution exceeded the numeric range.");
        }

        return result;
    }
}
