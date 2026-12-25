using System.Collections;
using MathForge.Numerics.Exceptions;
using Xunit;

namespace MathForge.Tests.Mathematics.Numerics.Exceptions;

public sealed class MathGuard_Shape_Tests
{
    [Fact]
    public void MathGuard_ChecksEmptinessAndLength_WhenUsingArraysSpansOrEnumerables()
    {
        var empty = Array.Empty<int>();
        var values = new[] { 1, 2 };
        IEnumerable<int> sequence = values;
        const string message = "bad length";

        var emptyError = Assert.Throws<ArgumentException>(() => MathGuard.ThrowIfEmpty(empty, message: message));
        var mismatch = Assert.Throws<ArgumentException>(() => MathGuard.ThrowIfLengthMismatch(values.AsSpan(), 1, message: message));
        var valid = Record.Exception(() =>
        {
            MathGuard.ThrowIfEmpty(values.AsSpan());
            MathGuard.ThrowIfEmpty((ReadOnlySpan<int>)values);
            MathGuard.ThrowIfEmpty(sequence);
            MathGuard.ThrowIfLengthMismatch(empty, 0);
            MathGuard.ThrowIfLengthMismatch(values.AsSpan(), 2);
            MathGuard.ThrowIfLengthMismatch((ReadOnlySpan<int>)values, 2);
            MathGuard.ThrowIfLengthMismatch(sequence, 2);
            MathGuard.ThrowIfLengthMismatch(values.Length, 2);
        });

        Assert.Equal(nameof(empty), emptyError.ParamName);
        Assert.Equal("values.AsSpan()", mismatch.ParamName);
        Assert.StartsWith(message, emptyError.Message, StringComparison.Ordinal);
        Assert.StartsWith(message, mismatch.Message, StringComparison.Ordinal);
        Assert.Null(valid);
    }

    [Fact]
    public void MathGuard_RejectsNullCollection_WhenEmptySpanWouldBeValid()
    {
        int[] array = null!;
        IEnumerable<int> sequence = null!;

        var emptyArray = Assert.Throws<ArgumentNullException>(() => MathGuard.ThrowIfEmpty(array));
        var emptyEnumerable = Assert.Throws<ArgumentNullException>(() => MathGuard.ThrowIfEmpty(sequence));
        var arrayLength = Assert.Throws<ArgumentNullException>(() => MathGuard.ThrowIfLengthMismatch(array, 0));
        var enumerableLength = Assert.Throws<ArgumentNullException>(() => MathGuard.ThrowIfLengthMismatch(sequence, 0));

        Assert.Equal(nameof(array), emptyArray.ParamName);
        Assert.Equal(nameof(array), arrayLength.ParamName);
        Assert.Equal(nameof(sequence), emptyEnumerable.ParamName);
        Assert.Equal(nameof(sequence), enumerableLength.ParamName);
    }

    [Fact]
    public void MathGuard_StopsEarlyAndDisposesEnumerator_WhenStreamingInput()
    {
        var visited = 0;
        var disposed = false;
        var values = Stream();

        var error = Assert.Throws<ArgumentException>(() => MathGuard.ThrowIfLengthMismatch(values, 2));

        Assert.Equal(nameof(values), error.ParamName);
        Assert.Equal(3, visited);
        Assert.True(disposed);
       
        return;

        IEnumerable<int> Stream()
        {
            try
            {
                for (var index = 0; index < 3; index++)
                {
                    visited++;
                    yield return index;
                }

                throw new InvalidOperationException("The check must not read beyond the required prefix.");
            }
            finally
            {
                disposed = true;
            }
        }
    }

    [Fact]
    public void Empty_ReadsOnlyOneItem_WhenSourceIsStreaming()
    {
        var visited = 0;
        var disposed = false;
        var values = Stream();

        var error = Record.Exception(() => MathGuard.ThrowIfEmpty(values));

        Assert.Null(error);
        Assert.Equal(1, visited);
        Assert.True(disposed);
       
        return;

        IEnumerable<int> Stream()
        {
            try
            {
                visited++;
                yield return 7;
                throw new InvalidOperationException("Do not enumerate beyond the first value.");
            }
            finally
            {
                disposed = true;
            }
        }
    }

    [Fact]
    public void Length_SkipsEnumeration_WhenCountIsKnownOrExpectedLengthIsNegative()
    {
        var values = new CountOnlyCollection(2);

        var unknown = Unknown();

        var valid = Record.Exception(() =>
        {
            MathGuard.ThrowIfEmpty(values);
            MathGuard.ThrowIfLengthMismatch(values, 2);
        });
        var negative = Assert.Throws<ArgumentException>(() => MathGuard.ThrowIfLengthMismatch(unknown, -1));
        var mismatch = Assert.Throws<ArgumentException>(() => MathGuard.ThrowIfLengthMismatch(values, 1));

        Assert.Null(valid);
        Assert.Equal(nameof(unknown), negative.ParamName);
        Assert.Equal(nameof(values), mismatch.ParamName);
        return;

        IEnumerable<int> Unknown()
        {
            yield return Fail();
        }

        static int Fail() => throw new InvalidOperationException("The negative length check must not enumerate.");
    }

    [Fact]
    public void MathGuard_PreservesConstructor_WhenCheckingSpanAndCount()
    {
        var values = Array.Empty<int>();
        var expected = new ArgumentOutOfRangeException(paramName: null);
        const string message = "wrong shape";

        var empty = Assert.Throws<ArgumentOutOfRangeException>(() => MathGuard.ThrowIfEmpty(values.AsSpan(), MathGuardExceptionKind.OutOfRangeDefault, null, null));
        var span = Assert.Throws<ArgumentOutOfRangeException>(() => MathGuard.ThrowIfLengthMismatch((ReadOnlySpan<int>)values, 1, MathGuardExceptionKind.OutOfRange, nameof(values), message));
        var count = Assert.Throws<ArgumentException>(() => MathGuard.ThrowIfLengthMismatch(1, -1, MathGuardExceptionKind.Argument, null, message));

        Assert.Equal(expected.Message, empty.Message);
        Assert.Null(empty.ActualValue);
        Assert.Equal(nameof(values), span.ParamName);
        Assert.StartsWith(message, span.Message, StringComparison.Ordinal);
        Assert.Null(span.ActualValue);
        Assert.Null(count.ParamName);
        Assert.Equal(message, count.Message);
    }

    private sealed class CountOnlyCollection(int count) : IReadOnlyCollection<int>
    {
        public int Count => count;
        
        public IEnumerator<int> GetEnumerator() => throw new InvalidOperationException("Count is sufficient.");
        
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
