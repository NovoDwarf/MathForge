using System.Runtime.CompilerServices;

namespace MathForge.Numerics.Exceptions;

public static partial class MathGuard
{
    /// <summary>Throws when two two-dimensional shapes have different extents.</summary>
    /// <param name="actual">The observed width and height (or row and column counts).</param>
    /// <param name="expected">The required extents, in the same order.</param>
    /// <param name="paramName">The argument name; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message.</param>
    /// <exception cref="ArgumentException">At least one extent differs.</exception>
    public static void ThrowIfDimensionsMismatch((int, int) actual, (int, int) expected, [CallerArgumentExpression(nameof(actual))] string? paramName = null, string? message = null)
    {
        if (actual != expected)
            throw new ArgumentException(message ?? "Dimensions must match.", paramName);
    }

    /// <summary>Throws when both operands refer to the same object, including two null references.</summary>
    /// <param name="value">The checked reference.</param>
    /// <param name="other">The reference that must be distinct.</param>
    /// <param name="paramName">The argument name; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message.</param>
    /// <exception cref="ArgumentException">The references are identical.</exception>
    public static void ThrowIfSameReference(object? value, object? other, [CallerArgumentExpression(nameof(value))] string? paramName = null, string? message = null)
    {
        if (ReferenceEquals(value, other))
            throw new ArgumentException(message ?? "References must be distinct.", paramName);
    }

    /// <summary>Throws when an enum value is not a named constant.</summary>
    /// <typeparam name="TEnum">The enum type.</typeparam>
    /// <param name="value">The value to validate.</param>
    /// <param name="paramName">The argument name; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message.</param>
    /// <exception cref="ArgumentOutOfRangeException">The value is not defined by the enum.</exception>
    /// <remarks>Combined flags must themselves be declared to pass this check.</remarks>
    public static void ThrowIfNotDefined<TEnum>(TEnum value, [CallerArgumentExpression(nameof(value))] string? paramName = null, string? message = null)
        where TEnum : struct, Enum
    {
        if (!Enum.IsDefined(value))
            throw new ArgumentOutOfRangeException(paramName, value, message);
    }

    /// <summary>Throws when an enum value is not a named constant, using the specified exception.</summary>
    /// <typeparam name="TEnum">The enum type.</typeparam>
    /// <param name="value">The value to validate.</param>
    /// <param name="exceptionKind">The exception to throw.</param>
    /// <param name="paramName">The argument name for argument exceptions; ignored otherwise.</param>
    /// <param name="message">The error message.</param>
    /// <exception cref="ArgumentException">The value is undefined and Argument is requested.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The value is undefined and an out-of-range exception is requested, or the exception kind is unknown.</exception>
    /// <exception cref="ArithmeticException">The value is undefined and Arithmetic is requested.</exception>
    /// <exception cref="OverflowException">The value is undefined and Overflow is requested.</exception>
    /// <exception cref="InvalidOperationException">The value is undefined and InvalidOperation is requested.</exception>
    /// <exception cref="DivideByZeroException">The value is undefined and DivideByZero is requested.</exception>
    public static void ThrowIfNotDefined<TEnum>(TEnum value, MathGuardExceptionKind exceptionKind, string? paramName, string? message)
        where TEnum : struct, Enum
        => ThrowExceptionIf(!Enum.IsDefined(value), exceptionKind, paramName, message);

    /// <summary>Throws when an array is null or does not have the exact required length.</summary>
    /// <typeparam name="T">The element type.</typeparam>
    /// <param name="values">The array to validate.</param>
    /// <param name="expectedLength">The required number of elements.</param>
    /// <param name="paramName">The argument name; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message.</param>
    /// <exception cref="ArgumentException">The array is null or has a different length.</exception>
    public static void ThrowIfNullOrLengthMismatch<T>([System.Diagnostics.CodeAnalysis.NotNull] T[]? values, int expectedLength, [CallerArgumentExpression(nameof(values))] string? paramName = null, string? message = null)
    {
        if (values is null || values.Length != expectedLength)
            throw new ArgumentException(message ?? $"Array must contain exactly {expectedLength} elements.", paramName);
    }

    /// <summary>Throws when two spans overlap in memory.</summary>
    /// <typeparam name="T">The element type.</typeparam>
    /// <param name="values">The checked span.</param>
    /// <param name="other">The span that must not overlap it.</param>
    /// <param name="paramName">The argument name; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message.</param>
    /// <exception cref="ArgumentException">The spans overlap.</exception>
    public static void ThrowIfOverlapping<T>(ReadOnlySpan<T> values, ReadOnlySpan<T> other,
        [CallerArgumentExpression(nameof(values))] string? paramName = null, string? message = null)
    {
        if (values.Overlaps(other))
            throw new ArgumentException(message ?? "Buffers must not overlap.", paramName);
    }

    /// <summary>Throws when a collection contains a null element.</summary>
    /// <typeparam name="T">The element type.</typeparam>
    /// <param name="values">The collection to validate.</param>
    /// <param name="paramName">The argument name; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message.</param>
    /// <exception cref="ArgumentNullException">The array is null.</exception>
    /// <exception cref="ArgumentException">An array element is null.</exception>
    public static void ThrowIfAnyNull<T>(T?[] values, [CallerArgumentExpression(nameof(values))] string? paramName = null, string? message = null)
        where T : class
    {
        ThrowIfNull(values, paramName);

        for (var index = 0; index < values.Length; index++)
        {
            var value = values[index];
           
            if (value is null)
                throw new ArgumentException(message ?? "Elements must not be null.", paramName);
        }
    }
}
