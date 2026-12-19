using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace MathForge.Fields;

public sealed partial class Field<TValue>
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ref TValue GetUnchecked(int index)
        => ref Values[index];

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ref TValue GetUnchecked(int x, int y)
        => ref GetUnchecked(GetIndexUnchecked(x, y));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetUnchecked(int index, TValue value)
        => GetUnchecked(index) = value;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetUnchecked(int x, int y, TValue value)
        => GetUnchecked(x, y) = value;
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ref TValue GetClamped(int x, int y)
        => ref GetUnchecked(FieldBoundary.Clamp(x, Width), FieldBoundary.Clamp(y, Height));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ref TValue GetWrapped(int x, int y)
        => ref GetUnchecked(FieldBoundary.Wrap(x, Width), FieldBoundary.Wrap(y, Height));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ref TValue GetMirrored(int x, int y)
        => ref GetUnchecked(FieldBoundary.Mirror(x, Width), FieldBoundary.Mirror(y, Height));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ref TValue GetReflected(int x, int y)
        => ref GetUnchecked(FieldBoundary.Reflect(x, Width), FieldBoundary.Reflect(y, Height));
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int GetIndexUnchecked(int x, int y) 
        => y * Width + x;
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int GetIndex(int x, int y)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(x);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(x, Width);

        ArgumentOutOfRangeException.ThrowIfNegative(y);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(y, Height);

        return GetIndexUnchecked(x, y);
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Contains(int x, int y) => (uint)x < (uint)Width && (uint)y < (uint)Height;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Contains(int index) => (uint)index < (uint)Length;
    
    public Span<TValue> GetRowSpan(int y)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(y);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(y, Height);

        return Values.Slice(y * Width, Width);
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public TValue GetOrDefault(int x, int y, TValue defaultValue = default!)
    {
        var values = Values;

        return Contains(x, y)
            ? values[GetIndexUnchecked(x, y)]
            : defaultValue;
    }
    
    public bool TryGet(int x, int y, [MaybeNullWhen(false)] out TValue value)
    {
        var values = Values;

        if (!Contains(x, y))
        {
            value = default;
            return false;
        }

        value = values[GetIndexUnchecked(x, y)];
        return true;
    }
    
    public bool TrySet(int x, int y, TValue value)
    {
        var values = Values;

        if (!Contains(x, y))
            return false;

        values[GetIndexUnchecked(x, y)] = value;
        return true;
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public TValue Sample(int x, int y, FieldBoundaryMode mode = FieldBoundaryMode.Throw, TValue constant = default!)
    {
        return mode switch
        {
            FieldBoundaryMode.Throw => this[x, y],
            FieldBoundaryMode.Clamp => GetClamped(x, y),
            FieldBoundaryMode.Wrap => GetWrapped(x, y),
            FieldBoundaryMode.Mirror => GetMirrored(x, y),
            FieldBoundaryMode.Reflect => GetReflected(x, y),
            FieldBoundaryMode.Constant => GetOrDefault(x, y, constant),

            _ => throw new ArgumentOutOfRangeException(nameof(mode))
        };
    }
    
    public void Dispose()
    {
        var buffer = Interlocked.Exchange(ref _values, value: null);

        if (buffer is null)
            return;

        _pool?.Return(buffer,clearArray: RuntimeHelpers.IsReferenceOrContainsReferences<TValue>());
    }
}