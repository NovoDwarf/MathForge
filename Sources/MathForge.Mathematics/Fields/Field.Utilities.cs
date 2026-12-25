using System.Buffers;
using System.Runtime.CompilerServices;
using MathForge.Numerics.Exceptions;

namespace MathForge.Fields;

public sealed partial class Field<TValue>
{
	public Span<TValue> AsSpan() => Values;

	public ReadOnlySpan<TValue> AsReadOnlySpan() => Values;

	public TValue[] ToArray() => Values.ToArray();
	
	public void Fill(TValue value) => Values.Fill(value);

	public void Clear() => Values.Clear();
	
	public void CopyTo(Span<TValue> destination) => Values.CopyTo(destination);

	public void CopyFrom(ReadOnlySpan<TValue> source)
	{
		MathGuard.ThrowIfNotEquals(source.Length, Length, MathGuardExceptionKind.Argument, nameof(source), "Source length must match field length.");

		source.CopyTo(Values);
	}

	public void CopyTo(Field<TValue> destination)
	{
		ArgumentNullException.ThrowIfNull(destination);

		MathGuard.ThrowIfDimensionsMismatch((destination.Width, destination.Height), (Width, Height), nameof(destination), "Field dimensions must match.");

		Values.CopyTo(destination.Values);
	}

	public void CopyFrom(Field<TValue> source)
	{
		ArgumentNullException.ThrowIfNull(source);
		
		source.CopyTo(this);
	}
	
	public bool HasSameDimensions<TOther>(Field<TOther> other)
	{
		ArgumentNullException.ThrowIfNull(other);

		return Width == other.Width && Height == other.Height;
	}
	
	public Field<TValue> Clone()
	{
		var values = Values;
		var result = new Field<TValue>(Width, Height);

		values.CopyTo(result.Values);

		return result;
	}

	public Field<TValue> ClonePooled(ArrayPool<TValue>? pool = null)
	{
		var values = Values;
		var result = Field.Rent(Width, Height, clear: false, pool: pool);

		try
		{
			values.CopyTo(result.Values);
			return result;
		}
		catch
		{
			result.Dispose();
			throw;
		}
	}
	
	public void Generate(Func<int, int, TValue> generator)
	{
		ArgumentNullException.ThrowIfNull(generator);

		var values = Values;
		var index = 0;

		for (var y = 0; y < Height; y++)
		for (var x = 0; x < Width; x++)
			values[index++] = generator(x, y);
	}
	
	public void Transform(Func<TValue, TValue> transform)
	{
		ArgumentNullException.ThrowIfNull(transform);

		var values = Values;

		for (var i = 0; i < values.Length; i++) 
			values[i] = transform(values[i]);
	}
	
	public void Transform(Func<int, int, TValue, TValue> transform)
	{
		ArgumentNullException.ThrowIfNull(transform);

		var values = Values;
		var index = 0;

		for (var y = 0; y < Height; y++)
		for (var x = 0; x < Width; x++)
		{
			values[index] = transform(x, y, values[index]);
			index++;
		}
	}
	
	public Field<TResult> Map<TResult>(Func<TValue, TResult> selector)
	{
		ArgumentNullException.ThrowIfNull(selector);

		var result = new Field<TResult>(Width, Height);

		Map(result, selector);

		return result;
	}
	
	public void Map<TResult>(Field<TResult> destination, Func<TValue, TResult> selector)
	{
		ArgumentNullException.ThrowIfNull(destination);
		ArgumentNullException.ThrowIfNull(selector);

		MathGuard.ThrowIfDimensionsMismatch((destination.Width, destination.Height), (Width, Height), nameof(destination), "Field dimensions must match.");

		var source = Values;
		var target = destination.Values;

		for (var i = 0; i < source.Length; i++) 
			target[i] = selector(source[i]);
	}
	
	public Field<TResult> Zip<TOther, TResult>(Field<TOther> other, Func<TValue, TOther, TResult> selector)
	{
		ArgumentNullException.ThrowIfNull(other);
		ArgumentNullException.ThrowIfNull(selector);

		MathGuard.ThrowIfDimensionsMismatch((other.Width, other.Height), (Width, Height), nameof(other), "Field dimensions must match.");

		var result = new Field<TResult>(Width, Height);

		Zip(other, result, selector);

		return result;
	}
	
	public void Zip<TOther, TResult>(Field<TOther> other, Field<TResult> destination, Func<TValue, TOther, TResult> selector)
	{
		EnsureSameDimensions(other);
		EnsureSameDimensions(destination);
		
		ArgumentNullException.ThrowIfNull(selector);

		var left = Values;
		var right = other.Values;
		var target = destination.Values;

		for (var i = 0; i < left.Length; i++)
			target[i] = selector(left[i], right[i]);
	}
	
	public void ForEach(Action<TValue> action)
	{
		ArgumentNullException.ThrowIfNull(action);

		foreach (var value in Values) 
			action(value);
	}
	
	public void ForEach(Action<int, int, TValue> action)
	{
		ArgumentNullException.ThrowIfNull(action);

		var values = Values;
		var index = 0;

		for (var y = 0; y < Height; y++)
		for (var x = 0; x < Width; x++)
			action(x, y, values[index++]);
	}
	
	public void ForEachRef(FieldRefAction<TValue> action)
	{
		ArgumentNullException.ThrowIfNull(action);

		foreach (ref var value in Values) 
			action(ref value);
	}
	
	public void ForEachRef(FieldIndexedRefAction<TValue> action)
	{
		ArgumentNullException.ThrowIfNull(action);

		var values = Values;
		var index = 0;

		for (var y = 0; y < Height; y++)
		for (var x = 0; x < Width; x++)
			action(x, y, ref values[index++]);
	}
	
	public void GenerateParallel(Func<int, int, TValue> generator, ParallelOptions? options = null)
	{
		ArgumentNullException.ThrowIfNull(generator);

		var buffer = GetBuffer();
		var width = Width;

		Parallel.For(0, Height, options ?? new ParallelOptions(), Action);
		
		return;

		void Action(int y)
		{
			var index = y * width;

			for (var x = 0; x < width; x++) 
				buffer[index++] = generator(x, y);
		}
	}
	
	public void TransformParallel(Func<TValue, TValue> transform, ParallelOptions? options = null)
	{
		ArgumentNullException.ThrowIfNull(transform);

		var buffer = GetBuffer();
		var width = Width;

		Parallel.For(0, Height, options ?? new ParallelOptions(), Action);
		
		return;

		void Action(int y)
		{
			var start = y * width;
			var end = start + width;

			for (var i = start; i < end; i++) 
				buffer[i] = transform(buffer[i]);
		}
	}
	
	public void MapParallel<TResult>(Field<TResult> destination, Func<TValue, TResult> selector, ParallelOptions? options = null)
	{
		EnsureSameDimensions(destination);
		
		ArgumentNullException.ThrowIfNull(selector);

		var source = GetBuffer();
		var target = destination.GetBuffer();
		var width = Width;

		Parallel.For(0, Height, options ?? new ParallelOptions(), Action);

		return;

		void Action(int y)
		{
			var start = y * width;
			var end = start + width;

			for (var i = start; i < end; i++)
				target[i] = selector(source[i]);
		}
	}
	
	public void ZipParallel<TOther, TResult>(Field<TOther> other, Field<TResult> destination, Func<TValue, TOther, TResult> selector, ParallelOptions? options = null)
	{
		EnsureSameDimensions(other);
		EnsureSameDimensions(destination);
		
		ArgumentNullException.ThrowIfNull(selector);

		var left = GetBuffer();
		var right = other.GetBuffer();
		var target = destination.GetBuffer();
		var width = Width;

		Parallel.For(0, Height, options ?? new ParallelOptions(), Action);

		return;

		void Action(int y)
		{
			var start = y * width;
			var end = start + width;

			for (var i = start; i < end; i++)
				target[i] = selector(left[i], right[i]);
		}
	}
	
	internal void EnsureSameDimensions<TOther>(Field<TOther> other, [CallerArgumentExpression(nameof(other))] string? paramName = null)
	{
		ArgumentNullException.ThrowIfNull(other, paramName);

		MathGuard.ThrowIfDimensionsMismatch((other.Width, other.Height), (Width, Height), paramName, "Field dimensions must match.");
	}
}