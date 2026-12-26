using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using MathForge.Buffers.Operations;
using MathForge.Numerics.Exceptions;

namespace MathForge.Buffers.Transformers;

/// <summary>Applies a byte operation to a buffer using packed instructions where available.</summary>
/// <typeparam name="TOperation">Operation applied to the input elements.</typeparam>
public static class SimdByteTransformer<TOperation> where TOperation : struct, IByteOperation
{
    /// <summary>Writes the transformed input into the caller's destination buffer.</summary>
    public static void Transform(ReadOnlySpan<byte> source, Span<byte> destination, byte a = 0, byte b = 0)
    {
        MathGuard.ThrowIfLessThan(destination.Length, source.Length, nameof(destination), "Destination buffer is too small.");

        if (source.IsEmpty)
            return;

        destination = destination[..source.Length];

        if (source.Overlaps(destination, out var offset) && offset > 0)
        {
            for (var i = source.Length - 1; i >= 0; i--)
                destination[i] = TOperation.Apply(source[i], a, b);

            return;
        }

        var index = 0;

        if (Vector512.IsHardwareAccelerated)
            index = TransformBlocks<Vector512<byte>, TOperation>(source, destination, index, Vector512.Create(a), Vector512.Create(b));

        if (Vector256.IsHardwareAccelerated)
            index = TransformBlocks<Vector256<byte>, TOperation>(source, destination, index, Vector256.Create(a), Vector256.Create(b));

        if (Vector128.IsHardwareAccelerated)
            index = TransformBlocks<Vector128<byte>, TOperation>(source, destination, index, Vector128.Create(a), Vector128.Create(b));

        if (Vector64.IsHardwareAccelerated)
            index = TransformBlocks<Vector64<byte>, TOperation>(source, destination, index, Vector64.Create(a), Vector64.Create(b));

        TransformBlocks<byte, TOperation>(source, destination, index, a, b);
    }

    private static int TransformBlocks<T, TOp>(ReadOnlySpan<byte> source, Span<byte> destination, int index, T a, T b)
        where T : unmanaged
        where TOp : struct, IByteOperation<T>
    {
        var src = MemoryMarshal.Cast<byte, T>(source[index..]);
        var dst = MemoryMarshal.Cast<byte, T>(destination[index..]);

        for (var i = 0; i < src.Length; i++)
            dst[i] = TOp.Apply(src[i], a, b);

        return index + src.Length * Unsafe.SizeOf<T>();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static T Apply<T, TOp>(T value, T a, T b)
        where T : unmanaged
        where TOp : struct, IByteOperation<T>
    {
        return TOp.Apply(value, a, b);
    }
}