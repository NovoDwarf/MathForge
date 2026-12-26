using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace MathForge.Fields;

public sealed partial class Field<TValue>
{
    /// <summary>Returns a reference to a cell without validating the coordinates individually.</summary>
    /// <param name="index">Zero-based offset in row-major order.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ref TValue GetUnchecked(int index)
        => ref Values[index];

    /// <summary>Returns a reference to a cell without validating the coordinates individually.</summary>
    /// <param name="x">Column coordinate.</param>
    /// <param name="y">Row coordinate.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ref TValue GetUnchecked(int x, int y)
        => ref GetUnchecked(GetIndexUnchecked(x, y));

    /// <summary>Writes a cell without validating the coordinates individually.</summary>
    /// <param name="index">Zero-based offset in row-major order.</param>
    /// <param name="value">Cell value written by the operation.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetUnchecked(int index, TValue value)
        => GetUnchecked(index) = value;

    /// <summary>Writes a cell without validating the coordinates individually.</summary>
    /// <param name="x">Column coordinate.</param>
    /// <param name="y">Row coordinate.</param>
    /// <param name="value">Cell value written by the operation.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetUnchecked(int x, int y, TValue value)
        => GetUnchecked(x, y) = value;
    
    /// <summary>Returns a reference to the nearest cell after clamping each coordinate.</summary>
    /// <param name="x">Column coordinate.</param>
    /// <param name="y">Row coordinate.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ref TValue GetClamped(int x, int y)
        => ref GetUnchecked(FieldBoundary.Clamp(x, Width), FieldBoundary.Clamp(y, Height));

    /// <summary>Returns a reference to the cell obtained by wrapping both coordinates periodically.</summary>
    /// <param name="x">Column coordinate.</param>
    /// <param name="y">Row coordinate.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ref TValue GetWrapped(int x, int y)
        => ref GetUnchecked(FieldBoundary.Wrap(x, Width), FieldBoundary.Wrap(y, Height));

    /// <summary>Mirrors coordinates at the boundary without repeating the edge cell.</summary>
    /// <param name="x">Column coordinate.</param>
    /// <param name="y">Row coordinate.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ref TValue GetMirrored(int x, int y)
        => ref GetUnchecked(FieldBoundary.Mirror(x, Width), FieldBoundary.Mirror(y, Height));

    /// <summary>Reflects coordinates across the boundary, repeating the edge cell.</summary>
    /// <param name="x">Column coordinate.</param>
    /// <param name="y">Row coordinate.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ref TValue GetReflected(int x, int y)
        => ref GetUnchecked(FieldBoundary.Reflect(x, Width), FieldBoundary.Reflect(y, Height));
    
    /// <summary>Computes the row-major offset without checking the coordinates.</summary>
    /// <param name="x">Column coordinate.</param>
    /// <param name="y">Row coordinate.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int GetIndexUnchecked(int x, int y) 
        => y * Width + x;
    
    /// <summary>Returns the row-major offset of a valid cell.</summary>
    /// <param name="x">Column coordinate.</param>
    /// <param name="y">Row coordinate.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int GetIndex(int x, int y)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(x);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(x, Width);

        ArgumentOutOfRangeException.ThrowIfNegative(y);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(y, Height);

        return GetIndexUnchecked(x, y);
    }
    
    /// <summary>Tests whether both coordinates are within the field.</summary>
    /// <param name="x">Column coordinate.</param>
    /// <param name="y">Row coordinate.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Contains(int x, int y) => (uint)x < (uint)Width && (uint)y < (uint)Height;

    /// <summary>Tests whether both coordinates are within the field.</summary>
    /// <param name="index">Zero-based offset in row-major order.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Contains(int index) => (uint)index < (uint)Length;
    
    /// <summary>Returns a writable span over one row of cells.</summary>
    /// <param name="y">Row coordinate.</param>
    public Span<TValue> GetRowSpan(int y)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(y);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(y, Height);

        return Values.Slice(y * Width, Width);
    }
    
    /// <summary>Reads the cell or returns a fallback when the coordinates are outside the field.</summary>
    /// <param name="x">Column coordinate.</param>
    /// <param name="y">Row coordinate.</param>
    /// <param name="defaultValue">Fallback for an invalid position.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public TValue GetOrDefault(int x, int y, TValue defaultValue = default!)
    {
        var values = Values;

        return Contains(x, y)
            ? values[GetIndexUnchecked(x, y)]
            : defaultValue;
    }
    
    /// <summary>Attempts to read the cell without throwing for out-of-range coordinates.</summary>
    /// <param name="x">Column coordinate.</param>
    /// <param name="y">Row coordinate.</param>
    /// <param name="value">Receives the cell value on success.</param>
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
    
    /// <summary>Writes the cell if its coordinates are valid and reports whether it was written.</summary>
    /// <param name="x">Column coordinate.</param>
    /// <param name="y">Row coordinate.</param>
    /// <param name="value">Cell value written by the operation.</param>
    public bool TrySet(int x, int y, TValue value)
    {
        var values = Values;

        if (!Contains(x, y))
            return false;

        values[GetIndexUnchecked(x, y)] = value;
        return true;
    }
    
    /// <summary>Reads the requested cell using the supplied boundary policy for out-of-range coordinates.</summary>
    /// <param name="x">Column coordinate.</param>
    /// <param name="y">Row coordinate.</param>
    /// <param name="mode">Policy for coordinates outside the field.</param>
    /// <param name="constant">Fallback used by the constant boundary mode.</param>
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
    
    /// <summary>Releases the field storage and returns a rented array to its pool.</summary>
    public void Dispose()
    {
        var buffer = Interlocked.Exchange(ref _values, value: null);

        if (buffer is null)
            return;

        _pool?.Return(buffer,clearArray: RuntimeHelpers.IsReferenceOrContainsReferences<TValue>());
    }
}