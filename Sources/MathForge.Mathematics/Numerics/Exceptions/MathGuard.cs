using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Intervals;

namespace MathForge.Numerics.Exceptions;

/// <summary>Provides guards for numeric arguments.</summary>
/// <remarks>Numeric guards throw <see cref="ArgumentOutOfRangeException"/>. Use ThrowIfInvalidArgument for general argument errors.
/// Comparison guards use the numeric type's comparison semantics; they do not reject NaN on their own.</remarks>
public static class MathGuard
{
    /// <summary>Throws when the value is NaN or infinite.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The value satisfies the guard condition.</exception>
    public static void ThrowIfNotFinite<TNumber>(TNumber number, [CallerArgumentExpression(nameof(number))] string? paramName = null)
        where TNumber : INumber<TNumber> 
        => ThrowIfNotFinite(number, paramName, "Value should be a finite.");

    /// <summary>Throws when the value is NaN or infinite.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The value satisfies the guard condition.</exception>
    public static void ThrowIfNotFinite<TNumber>(TNumber number, string? paramName, string message)
        where TNumber : INumber<TNumber>
    {
        if (!TNumber.IsFinite(number))
            throw new ArgumentOutOfRangeException(paramName ?? nameof(number), number, message);
    }

    /// <summary>Throws when the value is outside the specified interval, including its endpoint rules.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The value satisfies the guard condition.</exception>
    public static void ThrowIfNotInRange<TNumber>(TNumber number, Interval<TNumber> interval, [CallerArgumentExpression(nameof(number))] string? paramName = null)
        where TNumber : INumber<TNumber> 
        => ThrowIfNotInRange(number, interval, paramName, "Value must belong to the specified interval.");

    /// <summary>Throws when the value is outside the specified interval, including its endpoint rules.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The value satisfies the guard condition.</exception>
    public static void ThrowIfNotInRange<TNumber>(TNumber number, Interval<TNumber> interval, string? paramName, string message)
        where TNumber : INumber<TNumber>
    {
        if (!interval.Contains(number))
            throw new ArgumentOutOfRangeException(paramName ?? nameof(number), number, message);
    }

    /// <summary>Throws when the value is NaN.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The value satisfies the guard condition.</exception>
    public static void ThrowIfIsNaN<TNumber>(TNumber number, [CallerArgumentExpression(nameof(number))] string? paramName = null)
        where TNumber : INumber<TNumber> 
        => ThrowIfIsNaN(number, paramName, "Value should be a number.");

    /// <summary>Throws when the value is NaN.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The value satisfies the guard condition.</exception>
    public static void ThrowIfIsNaN<TNumber>(TNumber number, string? paramName, string message)
        where TNumber : INumber<TNumber>
    {
        if (TNumber.IsNaN(number))
            throw new ArgumentOutOfRangeException(paramName ?? nameof(number), message);
    }

    /// <summary>Throws when the value is positive or negative infinity.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The value satisfies the guard condition.</exception>
    public static void ThrowIfIsInfinity<TNumber>(TNumber number, [CallerArgumentExpression(nameof(number))] string? paramName = null, string message = "Value must not be infinite.")
        where TNumber : INumber<TNumber>
    {
        if (TNumber.IsInfinity(number))
            throw new ArgumentOutOfRangeException(paramName, number, message);
    }

    /// <summary>Throws when the value equals zero.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The value satisfies the guard condition.</exception>
    public static void ThrowIfZero<TNumber>(TNumber number, [CallerArgumentExpression(nameof(number))] string? paramName = null, string message = "Value must not be zero.")
        where TNumber : INumber<TNumber>
    {
        if (number == TNumber.Zero)
            throw new ArgumentOutOfRangeException(paramName, number, message);
    }
    
    /// <summary>Throws when the value is nonzero.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The value satisfies the guard condition.</exception>
    public static void ThrowIfNotZero<TNumber>(TNumber number, [CallerArgumentExpression(nameof(number))] string? paramName = null, string message = "Value must be zero.")
        where TNumber : INumber<TNumber>
    {
        if (number != TNumber.Zero)
            throw new ArgumentOutOfRangeException(paramName, number, message);
    }

    /// <summary>Throws when the value is less than zero.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The value satisfies the guard condition.</exception>
    public static void ThrowIfNegative<TNumber>(TNumber number, [CallerArgumentExpression(nameof(number))] string? paramName = null, string message = "Value must not be negative.")
        where TNumber : INumber<TNumber>
    {
        if (number < TNumber.Zero)
            throw new ArgumentOutOfRangeException(paramName, number, message);
    }

    /// <summary>Throws when the value is less than or equal to zero.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The value satisfies the guard condition.</exception>
    public static void ThrowIfNegativeOrZero<TNumber>(TNumber number, [CallerArgumentExpression(nameof(number))] string? paramName = null, string message = "Value must be positive.")
        where TNumber : INumber<TNumber>
    {
        if (number <= TNumber.Zero)
            throw new ArgumentOutOfRangeException(paramName, number, message);
    }

    /// <summary>Throws when the value is greater than zero.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The value satisfies the guard condition.</exception>
    public static void ThrowIfPositive<TNumber>(TNumber number, [CallerArgumentExpression(nameof(number))] string? paramName = null, string message = "Value must not be positive.")
        where TNumber : INumber<TNumber>
    {
        if (number > TNumber.Zero)
            throw new ArgumentOutOfRangeException(paramName, number, message);
    }

    /// <summary>Throws when the value is greater than or equal to zero.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The value satisfies the guard condition.</exception>
    public static void ThrowIfPositiveOrZero<TNumber>(TNumber number, [CallerArgumentExpression(nameof(number))] string? paramName = null, string message = "Value must be negative.")
        where TNumber : INumber<TNumber>
    {
        if (number >= TNumber.Zero)
            throw new ArgumentOutOfRangeException(paramName, number, message);
    }

    /// <summary>Throws when the value is less than the specified bound.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The value satisfies the guard condition.</exception>
    public static void ThrowIfLessThan<TNumber>(TNumber number, TNumber other, [CallerArgumentExpression(nameof(number))] string? paramName = null, string? message = null)
        where TNumber : INumber<TNumber>
    {
        if (number < other)
            throw new ArgumentOutOfRangeException(paramName, number, message ?? $"Value must be greater than or equal to {other}.");
    }

    /// <summary>Throws when the value is less than or equal to the specified bound.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The value satisfies the guard condition.</exception>
    public static void ThrowIfLessThanOrEqual<TNumber>(TNumber number, TNumber other, [CallerArgumentExpression(nameof(number))] string? paramName = null, string? message = null)
        where TNumber : INumber<TNumber>
    {
        if (number <= other)
            throw new ArgumentOutOfRangeException(paramName, number, message ?? $"Value must be greater than {other}.");
    }

    /// <summary>Throws when the value is greater than the specified bound.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The value satisfies the guard condition.</exception>
    public static void ThrowIfGreaterThan<TNumber>(TNumber number, TNumber other, [CallerArgumentExpression(nameof(number))] string? paramName = null, string? message = null)
        where TNumber : INumber<TNumber>
    {
        if (number > other)
            throw new ArgumentOutOfRangeException(paramName, number, message ?? $"Value must be less than or equal to {other}.");
    }

    /// <summary>Throws when the value is greater than or equal to the specified bound.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The value satisfies the guard condition.</exception>
    public static void ThrowIfGreaterThanOrEqual<TNumber>(TNumber number, TNumber other, [CallerArgumentExpression(nameof(number))] string? paramName = null, string? message = null)
        where TNumber : INumber<TNumber>
    {
        if (number >= other)
            throw new ArgumentOutOfRangeException(paramName, number, message ?? $"Value must be less than {other}.");
    }
    
    /// <summary>
    /// Throws an exception if the specified value is not
    /// a finite probability in the interval [0, 1].
    /// </summary>
    public static void ThrowIfNotProbability<T>(T value, [CallerArgumentExpression(nameof(value))] string? parameterName = null) where T : IFloatingPoint<T>
    {
        if (!T.IsFinite(value) || value < T.Zero || value > T.One)
            throw new ArgumentOutOfRangeException(parameterName);
    }
    
    public static void ThrowIfTrue(bool value, [CallerArgumentExpression(nameof(value))] string? paramName = null, string? message = null)
    {
        if (value)
            throw new ArgumentOutOfRangeException(paramName, value, message ?? "Value must be false.");
    }
    
    public static void ThrowIfFalse(bool value, [CallerArgumentExpression(nameof(value))] string? paramName = null, string? message = null)
    {
        if (!value)
            throw new ArgumentOutOfRangeException(paramName, value, message ?? "Value must be true.");
    }
    
    public static void ThrowIfNotPowerOfTwo<TNumber>(TNumber number, [CallerArgumentExpression(nameof(number))] string? paramName = null, string? message = null)
        where TNumber : IBinaryInteger<TNumber>
    {
        if (!TNumber.IsPow2(number))
            throw new ArgumentOutOfRangeException(paramName, number, message ?? "Value must be a power of two.");
    }

    public static void ThrowIfEven<TNumber>(TNumber number, [CallerArgumentExpression(nameof(number))] string? paramName = null, string? message = null)
        where TNumber : IBinaryInteger<TNumber>
    {
        if (TNumber.IsEvenInteger(number))
            throw new ArgumentOutOfRangeException(paramName, number, message ?? "Value must be odd.");
    }

    public static void ThrowIfOdd<TNumber>(TNumber number, [CallerArgumentExpression(nameof(number))] string? paramName = null, string? message = null)
        where TNumber : IBinaryInteger<TNumber>
    {
        if (TNumber.IsOddInteger(number))
            throw new ArgumentOutOfRangeException(paramName, number, message ?? "Value must be even.");
    }

    public static void ThrowIfEquals<TNumber>(TNumber number, TNumber other, [CallerArgumentExpression(nameof(number))] string? paramName = null, string? message = null)
        where TNumber : INumber<TNumber>
    {
        if (number == other)
            throw new ArgumentOutOfRangeException(paramName, number, message ?? $"Value must not be equal to {other}.");
    }
    
    public static void ThrowIfNotEquals<TNumber>(TNumber number, TNumber other, [CallerArgumentExpression(nameof(number))] string? paramName = null, string? message = null)
        where TNumber : INumber<TNumber>
    {
        if (number != other)
            throw new ArgumentOutOfRangeException(paramName, number, message ?? $"Value must be equal {other}.");
    }

    /// <summary>Rejects values within the interval, respecting its endpoint rules.</summary>
    public static void ThrowIfInRange<TNumber>(TNumber number, Interval<TNumber> interval,
        [CallerArgumentExpression(nameof(number))] string? paramName = null, string? message = null)
        where TNumber : INumber<TNumber>
    {
        if (interval.Contains(number))
            throw new ArgumentOutOfRangeException(paramName, number, message ?? "Value must be outside the specified interval.");
    }

    /// <summary>Rejects a value outside the closed interval, including NaN and inverted bounds.</summary>
    public static void ThrowIfNotInRange<TNumber>(TNumber number, TNumber minimum, TNumber maximum,
        [CallerArgumentExpression(nameof(number))] string? paramName = null, string? message = null)
        where TNumber : INumber<TNumber>
    {
        if (!(number >= minimum && number <= maximum))
            throw new ArgumentOutOfRangeException(paramName, number, message ?? $"Value must be between {minimum} and {maximum}.");
    }

    /// <summary>Rejects a value unless it is finite and strictly positive.</summary>
    public static void ThrowIfNotPositiveFinite<TNumber>(TNumber number,
        [CallerArgumentExpression(nameof(number))] string? paramName = null, string? message = null)
        where TNumber : INumber<TNumber>
    {
        if (!TNumber.IsFinite(number) || number <= TNumber.Zero)
            throw new ArgumentOutOfRangeException(paramName, number, message ?? "Value must be finite and positive.");
    }

    /// <summary>Rejects a value unless it is finite and nonnegative.</summary>
    public static void ThrowIfNotNonNegativeFinite<TNumber>(TNumber number,
        [CallerArgumentExpression(nameof(number))] string? paramName = null, string? message = null)
        where TNumber : INumber<TNumber>
    {
        if (!TNumber.IsFinite(number) || number < TNumber.Zero)
            throw new ArgumentOutOfRangeException(paramName, number, message ?? "Value must be finite and nonnegative.");
    }

    /// <summary>Rejects zero and nonfinite scale factors.</summary>
    public static void ThrowIfNotNonZeroFinite<TNumber>(TNumber number,
        [CallerArgumentExpression(nameof(number))] string? paramName = null, string? message = null)
        where TNumber : INumber<TNumber>
    {
        if (!TNumber.IsFinite(number) || TNumber.IsZero(number))
            throw new ArgumentOutOfRangeException(paramName, number, message ?? "Value must be finite and nonzero.");
    }

    /// <summary>Rejects fractional and nonfinite values.</summary>
    public static void ThrowIfNotInteger<TNumber>(TNumber number,
        [CallerArgumentExpression(nameof(number))] string? paramName = null, string? message = null)
        where TNumber : INumber<TNumber>
    {
        if (!TNumber.IsInteger(number))
            throw new ArgumentOutOfRangeException(paramName, number, message ?? "Value must be an integer.");
    }

    /// <summary>Requires a probability strictly between zero and one.</summary>
    public static void ThrowIfNotOpenProbability<T>(T value,
        [CallerArgumentExpression(nameof(value))] string? parameterName = null) where T : IFloatingPoint<T>
    {
        if (!T.IsFinite(value) || value <= T.Zero || value >= T.One)
            throw new ArgumentOutOfRangeException(parameterName);
    }

    /// <summary>Checks a compound range condition without attaching an actual value to the exception.</summary>
    public static void ThrowIfOutOfRange([DoesNotReturnIf(true)] bool condition, string? paramName, string? message = null)
    {
        if (condition)
            throw new ArgumentOutOfRangeException(paramName, message);
    }

    /// <summary>Checks an argument invariant that is not a numeric range violation.</summary>
    public static void ThrowIfInvalidArgument([DoesNotReturnIf(true)] bool condition, string message, string? paramName = null)
    {
        if (condition)
            throw new ArgumentException(message, paramName);
    }
}
