using CodeAnalysis = System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace MathForge.Numerics.Exceptions;

public static partial class MathGuard
{
    /// <summary>
    /// Throws <see cref="ArgumentNullException"/> for a null argument.
    /// </summary>
    public static void ThrowIfNull([CodeAnalysis.NotNull] object? argument, [CallerArgumentExpression(nameof(argument))] string? paramName = null, string? message = null)
    {
        if (argument is null)
            throw new ArgumentNullException(paramName, message);
    }

    /// <summary>
    /// Rejects null and empty strings, allowing whitespace.
    /// </summary>
    public static void ThrowIfNullOrEmpty([CodeAnalysis.NotNull] string? argument, [CallerArgumentExpression(nameof(argument))] string? paramName = null, string? message = null)
    {
        if (message is null)
        {
            ArgumentException.ThrowIfNullOrEmpty(argument, paramName);
            return;
        }

        ThrowIfNull(argument, paramName, message);
        if (argument.Length == 0)
            throw new ArgumentException(message, paramName);
    }

    /// <summary>
    /// Rejects null, empty and whitespace-only strings.
    /// </summary>
    public static void ThrowIfNullOrWhiteSpace([CodeAnalysis.NotNull] string? argument, [CallerArgumentExpression(nameof(argument))] string? paramName = null, string? message = null)
    {
        if (message is null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(argument, paramName);
            return;
        }

        ThrowIfNull(argument, paramName, message);
       
        if (string.IsNullOrWhiteSpace(argument))
            throw new ArgumentException(message, paramName);
    }
}
