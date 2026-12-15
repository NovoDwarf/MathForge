using System.Buffers;
using System.Runtime.CompilerServices;
using MathForge.Numerics.Exceptions;

namespace MathForge.Fields;

public static class Field
{
    public static Field<TValue> Rent<TValue>(int width, int height, bool clear = true, ArrayPool<TValue>? pool = null)
    {
        MathArgumentException.ThrowIfNegativeOrZero(width);
        MathArgumentException.ThrowIfNegativeOrZero(height);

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
    
    public static Field<TValue> Generate<TValue>(int width, int height, Func<int, int, TValue> generator)
    {
        ArgumentNullException.ThrowIfNull(generator);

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
    
    public Field(int width, int height) : this(width, height, CreateBuffer(width, height), pool: null) { }

    internal Field(int width, int height, TValue[] buffer, ArrayPool<TValue>? pool)
    {
        MathArgumentException.ThrowIfNegativeOrZero(width);
        MathArgumentException.ThrowIfNegativeOrZero(height);

        var length = checked(width * height);

        MathArgumentException.ThrowIfGreaterThan(length, buffer.Length);
        
        Width = width;
        Height = height;
        Length = length;

        _pool = pool;
        _values = buffer;
    }

    public int Width { get; }

    public int Height { get; }

    public int Length { get; }
    
    public bool IsPooled => _pool is not null;

    public bool IsDisposed => Volatile.Read(ref _values) is null;
    
    public Span<TValue> Values
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => GetBuffer().AsSpan(0, Length);
    }
    
    public ref TValue this[int index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => ref Values[index];
    }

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
        MathArgumentException.ThrowIfNegativeOrZero(width);
        MathArgumentException.ThrowIfNegativeOrZero(height);
        
        return new TValue[checked(width * height)];
    }
}
