using System.Buffers;
using System.Runtime.CompilerServices;
using MathForge.Numerics.Exceptions;

namespace MathForge.Fields;

/// <summary>Creates rectangular fields with owned or rented row-major storage.</summary>
public static class Field
{
    /// <summary>Rents storage for a rectangular field. Dispose the field to return its buffer to the pool.</summary>
    /// <typeparam name="TValue">Type of an individual cell.</typeparam>
    /// <param name="width">Number of columns.</param>
    /// <param name="height">Number of rows.</param>
    /// <param name="clear">Whether to clear the active cells before returning the field.</param>
    /// <param name="pool">Array pool to rent from. Null selects the shared pool.</param>
    /// <returns>A disposable field backed by the rented buffer.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">A dimension is not positive.</exception>
    /// <exception cref="System.OverflowException">The cell count exceeds the supported array length.</exception>
    public static Field<TValue> Rent<TValue>(int width, int height, bool clear = true, ArrayPool<TValue>? pool = null)
    {
        MathGuard.ThrowIfNegativeOrZero(width);
        MathGuard.ThrowIfNegativeOrZero(height);

        var length = checked(width * height);

        pool ??= ArrayPool<TValue>.Shared;

        var buffer = pool.Rent(length);

        try
        {
            if (clear)
                buffer.AsSpan(0, length).Clear();

            return new Field<TValue>(width, height, buffer, pool);
        }
        catch
        {
            pool.Return(buffer, clearArray: RuntimeHelpers.IsReferenceOrContainsReferences<TValue>());
            throw;
        }
    }
    
    /// <summary>Computes each cell from its column and row in a new field.</summary>
    /// <typeparam name="TValue">Type of an individual cell.</typeparam>
    /// <param name="width">Number of columns.</param>
    /// <param name="height">Number of rows.</param>
    /// <param name="generator">Computes a value from the column and row.</param>
    public static Field<TValue> Generate<TValue>(int width, int height, Func<int, int, TValue> generator)
    {
        MathGuard.ThrowIfNull(generator);

        var result = new Field<TValue>(width, height);
        result.Generate(generator);

        return result;
    }
}

/// <summary>Owns a two-dimensional buffer, optionally rented from the shared array pool.</summary>
/// <remarks>
/// Not thread-safe. Spans obtained from Values must not be used after this instance is disposed.
/// </remarks>
public sealed partial class Field<TValue> : IDisposable
{
    private readonly ArrayPool<TValue>? _pool;
    
    /// <summary>Allocates a field with the specified number of columns and rows using owned storage.</summary>
    /// <param name="width">Number of columns.</param>
    /// <param name="height">Number of rows.</param>
    public Field(int width, int height) : this(width, height, CreateBuffer(width, height), pool: null) { }

    internal Field(int width, int height, TValue[] buffer, ArrayPool<TValue>? pool)
    {
        MathGuard.ThrowIfNegativeOrZero(width);
        MathGuard.ThrowIfNegativeOrZero(height);

        var length = checked(width * height);

        MathGuard.ThrowIfGreaterThan(length, buffer.Length);
        
        Width = width;
        Height = height;
        Length = length;

        _pool = pool;
        _values = buffer;
    }

    /// <summary>Gets the horizontal extent.</summary>
    public int Width { get; }

    /// <summary>Gets the vertical extent.</summary>
    public int Height { get; }

    /// <summary>Gets the product of width and height, excluding unused pool capacity.</summary>
    public int Length { get; }
    
    /// <summary>Indicates whether the backing array belongs to an array pool.</summary>
    public bool IsPooled => _pool is not null;

    /// <summary>Indicates whether the field has released its storage.</summary>
    public bool IsDisposed => Volatile.Read(ref _values) is null;
    
    /// <summary>Gets a view of the active cells in row-major order.</summary>
    public Span<TValue> Values
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => GetBuffer().AsSpan(0, Length);
    }
    
    /// <summary>Returns a reference to the cell at the specified index or coordinates.</summary>
    /// <param name="index">Zero-based offset in row-major order.</param>
    public ref TValue this[int index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => ref Values[index];
    }

    /// <summary>Returns a reference to the cell at the specified index or coordinates.</summary>
    /// <param name="x">Column coordinate.</param>
    /// <param name="y">Row coordinate.</param>
    public ref TValue this[int x, int y]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => ref Values[GetIndex(x, y)];
    }

    private TValue[]? _values;
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private TValue[] GetBuffer()
    {
        return Volatile.Read(ref _values) ?? throw new ObjectDisposedException(nameof(Field<>));
    }
    
    private static TValue[] CreateBuffer(int width, int height)
    {
        MathGuard.ThrowIfNegativeOrZero(width);
        MathGuard.ThrowIfNegativeOrZero(height);
        
        return new TValue[checked(width * height)];
    }
}
