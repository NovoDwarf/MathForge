using System.Runtime.CompilerServices;

namespace MathForge.Numerics.Exceptions;

public static partial class MathGuard
{
    /// <summary>Throws when the collection contains no elements.</summary>
    /// <typeparam name="T">The element type.</typeparam>
    /// <param name="values">The collection to validate.</param>
    /// <param name="paramName">The argument name; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; null uses the default.</param>
    /// <exception cref="ArgumentException">The collection is empty.</exception>
    /// <exception cref="ArgumentNullException">The collection is null.</exception>
    /// <remarks>Uses a known count if available. Otherwise consumes the sequence immediately, only as far as necessary, and disposes its enumerator.</remarks>
    public static void ThrowIfEmpty<T>(IEnumerable<T> values, [CallerArgumentExpression(nameof(values))] string? paramName = null, string? message = null)
    {
        ArgumentNullException.ThrowIfNull(values, paramName);
       
        if (TryGetLength(values, out var length))
        {
            if (length == 0)
                throw new ArgumentException(message ?? "The collection must not be empty.", paramName);
           
            return;
        }

        using var enumerator = values.GetEnumerator();
      
        if (!enumerator.MoveNext())
            throw new ArgumentException(message ?? "The collection must not be empty.", paramName);
    }

    /// <summary>Throws when the collection contains no elements.</summary>
    /// <typeparam name="T">The element type.</typeparam>
    /// <param name="values">The collection to validate.</param>
    /// <param name="paramName">The argument name; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; null uses the default.</param>
    /// <exception cref="ArgumentException">The collection is empty.</exception>
    public static void ThrowIfEmpty<T>(ReadOnlySpan<T> values, [CallerArgumentExpression(nameof(values))] string? paramName = null, string? message = null)
    {
        if (values.IsEmpty)
            throw new ArgumentException(message ?? "The collection must not be empty.", paramName);
    }

    /// <summary>Throws when the collection contains no elements.</summary>
    /// <typeparam name="T">The element type.</typeparam>
    /// <param name="values">The collection to validate.</param>
    /// <param name="paramName">The argument name; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; null uses the default.</param>
    /// <exception cref="ArgumentException">The collection is empty.</exception>
    /// <exception cref="ArgumentNullException">The collection is null.</exception>
    public static void ThrowIfEmpty<T>(T[] values, [CallerArgumentExpression(nameof(values))] string? paramName = null, string? message = null)
    {
        ArgumentNullException.ThrowIfNull(values, paramName);
        ThrowIfEmpty((ReadOnlySpan<T>)values, paramName, message);
    }

    /// <summary>Throws when the collection contains no elements.</summary>
    /// <typeparam name="T">The element type.</typeparam>
    /// <param name="values">The span to validate.</param>
    /// <param name="exceptionKind">The exact exception constructor to use upon failure.</param>
    /// <param name="paramName">The argument name for argument exceptions; ignored for other exceptions.</param>
    /// <param name="message">The error message passed unchanged; ignored for OutOfRangeDefault.</param>
    /// <exception cref="ArgumentException">The condition is satisfied and Argument is requested.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The condition is satisfied and an out-of-range exception is requested, or the exception kind is unknown.</exception>
    /// <exception cref="ArithmeticException">Validation fails and Arithmetic is requested.</exception>
    /// <exception cref="OverflowException">Validation fails and Overflow is requested.</exception>
    /// <exception cref="InvalidOperationException">Validation fails and InvalidOperation is requested.</exception>
    /// <exception cref="DivideByZeroException">Validation fails and DivideByZero is requested.</exception>
    public static void ThrowIfEmpty<T>(ReadOnlySpan<T> values, MathGuardExceptionKind exceptionKind, string? paramName, string? message)
        => ThrowExceptionIf(values.IsEmpty, exceptionKind, paramName, message);

    /// <summary>Throws when the collection length differs from the expected length.</summary>
    /// <typeparam name="T">The element type.</typeparam>
    /// <param name="values">The collection to validate.</param>
    /// <param name="expectedLength">The required number of elements.</param>
    /// <param name="paramName">The argument name; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; null uses the default.</param>
    /// <exception cref="ArgumentException">The observed length differs from the expected length.</exception>
    /// <exception cref="ArgumentNullException">The collection is null.</exception>
    /// <remarks>Uses a known count if available. Otherwise consumes the sequence immediately, only as far as necessary, and disposes its enumerator.</remarks>
    public static void ThrowIfLengthMismatch<T>(IEnumerable<T> values, int expectedLength, [CallerArgumentExpression(nameof(values))] string? paramName = null, string? message = null)
    {
        ArgumentNullException.ThrowIfNull(values, paramName);
       
        if (!HasExpectedLength(values, expectedLength))
            throw new ArgumentException(message ?? $"Collection length must equal {expectedLength}.", paramName);
    }

    /// <summary>Throws when the collection length differs from the expected length.</summary>
    /// <typeparam name="T">The element type.</typeparam>
    /// <param name="values">The collection to validate.</param>
    /// <param name="expectedLength">The required number of elements.</param>
    /// <param name="paramName">The argument name; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; null uses the default.</param>
    /// <exception cref="ArgumentException">The observed length differs from the expected length.</exception>
    public static void ThrowIfLengthMismatch<T>(ReadOnlySpan<T> values, int expectedLength, [CallerArgumentExpression(nameof(values))] string? paramName = null, string? message = null) 
        => ThrowIfLengthMismatch(values.Length, expectedLength, paramName, message);

    /// <summary>Throws when the collection length differs from the expected length.</summary>
    /// <typeparam name="T">The element type.</typeparam>
    /// <param name="values">The collection to validate.</param>
    /// <param name="expectedLength">The required number of elements.</param>
    /// <param name="paramName">The argument name; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; null uses the default.</param>
    /// <exception cref="ArgumentException">The observed length differs from the expected length.</exception>
    /// <exception cref="ArgumentNullException">The collection is null.</exception>
    public static void ThrowIfLengthMismatch<T>(T[] values, int expectedLength, [CallerArgumentExpression(nameof(values))] string? paramName = null, string? message = null)
    {
        ArgumentNullException.ThrowIfNull(values, paramName);
        ThrowIfLengthMismatch(values.Length, expectedLength, paramName, message);
    }

    /// <summary>Throws when the collection length differs from the expected length.</summary>
    /// <typeparam name="T">The element type.</typeparam>
    /// <param name="values">The span to validate.</param>
    /// <param name="expectedLength">The required number of elements.</param>
    /// <param name="exceptionKind">The exact exception constructor to use upon failure.</param>
    /// <param name="paramName">The argument name for argument exceptions; ignored for other exceptions.</param>
    /// <param name="message">The error message passed unchanged; ignored for OutOfRangeDefault.</param>
    /// <exception cref="ArgumentException">The condition is satisfied and Argument is requested.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The condition is satisfied and an out-of-range exception is requested, or the exception kind is unknown.</exception>
    /// <exception cref="ArithmeticException">Validation fails and Arithmetic is requested.</exception>
    /// <exception cref="OverflowException">Validation fails and Overflow is requested.</exception>
    /// <exception cref="InvalidOperationException">Validation fails and InvalidOperation is requested.</exception>
    /// <exception cref="DivideByZeroException">Validation fails and DivideByZero is requested.</exception>
    public static void ThrowIfLengthMismatch<T>(ReadOnlySpan<T> values, int expectedLength, MathGuardExceptionKind exceptionKind, string? paramName, string? message)
        => ThrowExceptionIf(values.Length != expectedLength, exceptionKind, paramName, message);

    /// <summary>Throws when two known lengths differ.</summary>
    /// <param name="actualLength">The observed length.</param>
    /// <param name="expectedLength">The required length.</param>
    /// <param name="paramName">The argument name; inferred from the checked expression when omitted.</param>
    /// <param name="message">Optional error message; null uses the default.</param>
    /// <exception cref="ArgumentException">The lengths differ.</exception>
    public static void ThrowIfLengthMismatch(int actualLength, int expectedLength, [CallerArgumentExpression(nameof(actualLength))] string? paramName = null, string? message = null)
    {
        if (actualLength != expectedLength)
            throw new ArgumentException(message ?? $"Collection length must equal {expectedLength}.", paramName);
    }

    /// <summary>Throws when two known lengths differ, using the specified constructor.</summary>
    /// <param name="actualLength">The observed length.</param>
    /// <param name="expectedLength">The required length.</param>
    /// <param name="exceptionKind">The exact exception constructor to use upon failure.</param>
    /// <param name="paramName">The argument name for argument exceptions; ignored for other exceptions.</param>
    /// <param name="message">The error message passed unchanged; ignored for OutOfRangeDefault.</param>
    /// <exception cref="ArgumentException">The lengths differ and Argument is requested.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The lengths differ and an out-of-range exception is requested, or the exception kind is unknown.</exception>
    /// <exception cref="ArithmeticException">Validation fails and Arithmetic is requested.</exception>
    /// <exception cref="OverflowException">Validation fails and Overflow is requested.</exception>
    /// <exception cref="InvalidOperationException">Validation fails and InvalidOperation is requested.</exception>
    /// <exception cref="DivideByZeroException">Validation fails and DivideByZero is requested.</exception>
    public static void ThrowIfLengthMismatch(int actualLength, int expectedLength, MathGuardExceptionKind exceptionKind, string? paramName, string? message)
        => ThrowExceptionIf(actualLength != expectedLength, exceptionKind, paramName, message);

    private static bool TryGetLength<T>(IEnumerable<T> values, out int length)
    {
        if (values is not IReadOnlyCollection<T> collection)
            return values.TryGetNonEnumeratedCount(out length);
        
        length = collection.Count;
        return true;

    }

    private static bool HasExpectedLength<T>(IEnumerable<T> values, int expectedLength)
    {
        if (expectedLength < 0)
            return false;
       
        if (TryGetLength(values, out var length))
            return length == expectedLength;

        using var enumerator = values.GetEnumerator();
        
        for (var index = 0; index < expectedLength; index++)
        {
            if (!enumerator.MoveNext())
                return false;
        }

        return !enumerator.MoveNext();
    }
}
