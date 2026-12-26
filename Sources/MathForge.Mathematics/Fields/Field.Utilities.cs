using System.Buffers;
using System.Runtime.CompilerServices;
using MathForge.Numerics.Exceptions;

namespace MathForge.Fields;

public sealed partial class Field<TValue>
{
	/// <summary>Returns a writable view of the underlying storage without copying it.</summary>
	public Span<TValue> AsSpan() => Values;

	/// <summary>Returns a read-only view over the field's active cells.</summary>
	public ReadOnlySpan<TValue> AsReadOnlySpan() => Values;

	/// <summary>Copies the elements into an independent array.</summary>
	public TValue[] ToArray() => Values.ToArray();
	
	/// <summary>Assigns the supplied value to every cell.</summary>
	/// <param name="value">Cell value written by the operation.</param>
	public void Fill(TValue value) => Values.Fill(value);

	/// <summary>Resets every cell to the element type's default value.</summary>
	public void Clear() => Values.Clear();
	
	/// <summary>Copies the active cells into the destination in row-major order.</summary>
	/// <param name="destination">Storage for the resulting cells.</param>
	public void CopyTo(Span<TValue> destination) => Values.CopyTo(destination);

	/// <summary>Replaces the active cells with the supplied row-major data.</summary>
	/// <param name="source">Source cells in row-major order.</param>
	public void CopyFrom(ReadOnlySpan<TValue> source)
	{
		MathGuard.ThrowIfNotEquals(source.Length, Length, MathGuardExceptionKind.Argument, nameof(source), "Source length must match field length.");

		source.CopyTo(Values);
	}

	/// <summary>Copies the active cells into the destination in row-major order.</summary>
	/// <param name="destination">Storage for the resulting cells.</param>
	public void CopyTo(Field<TValue> destination)
	{
		MathGuard.ThrowIfNull(destination);

		MathGuard.ThrowIfDimensionsMismatch((destination.Width, destination.Height), (Width, Height), nameof(destination), "Field dimensions must match.");

		Values.CopyTo(destination.Values);
	}

	/// <summary>Replaces the active cells with the supplied row-major data.</summary>
	/// <param name="source">Source cells in row-major order.</param>
	public void CopyFrom(Field<TValue> source)
	{
		MathGuard.ThrowIfNull(source);
		
		source.CopyTo(this);
	}
	
	/// <summary>Tests whether both fields have the same width and height.</summary>
	/// <typeparam name="TOther">Element type of the other operand.</typeparam>
	/// <param name="other">Second field with matching dimensions.</param>
	public bool HasSameDimensions<TOther>(Field<TOther> other)
	{
		MathGuard.ThrowIfNull(other);

		return Width == other.Width && Height == other.Height;
	}
	
	/// <summary>Creates an independent copy of the stored values.</summary>
	public Field<TValue> Clone()
	{
		var values = Values;
		var result = new Field<TValue>(Width, Height);

		values.CopyTo(result.Values);

		return result;
	}

	/// <summary>Copies the cells into a rented field that the caller must dispose.</summary>
	/// <param name="pool">Array pool to rent from. Null selects the shared pool.</param>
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
	
	/// <summary>Computes each cell from its column and row.</summary>
	/// <param name="generator">Computes a value from the column and row.</param>
	public void Generate(Func<int, int, TValue> generator)
	{
		MathGuard.ThrowIfNull(generator);

		var values = Values;
		var index = 0;

		for (var y = 0; y < Height; y++)
		for (var x = 0; x < Width; x++)
			values[index++] = generator(x, y);
	}
	
	/// <summary>Replaces each cell with the result of the transformation.</summary>
	/// <param name="transform">Computes the replacement value for a cell.</param>
	public void Transform(Func<TValue, TValue> transform)
	{
		MathGuard.ThrowIfNull(transform);

		var values = Values;

		for (var i = 0; i < values.Length; i++) 
			values[i] = transform(values[i]);
	}
	
	/// <summary>Replaces each cell with the result of the transformation.</summary>
	/// <param name="transform">Computes the replacement value for a cell.</param>
	public void Transform(Func<int, int, TValue, TValue> transform)
	{
		MathGuard.ThrowIfNull(transform);

		var values = Values;
		var index = 0;

		for (var y = 0; y < Height; y++)
		for (var x = 0; x < Width; x++)
		{
			values[index] = transform(x, y, values[index]);
			index++;
		}
	}
	
	/// <summary>Projects each cell to a result value in a new field.</summary>
	/// <typeparam name="TResult">Type of the resulting elements.</typeparam>
	/// <param name="selector">Maps the input cells to the output value.</param>
	public Field<TResult> Map<TResult>(Func<TValue, TResult> selector)
	{
		MathGuard.ThrowIfNull(selector);

		var result = new Field<TResult>(Width, Height);

		Map(result, selector);

		return result;
	}
	
	/// <summary>Projects each cell to a result value in the supplied destination.</summary>
	/// <typeparam name="TResult">Type of the resulting elements.</typeparam>
	/// <param name="destination">Storage for the resulting cells.</param>
	/// <param name="selector">Maps the input cells to the output value.</param>
	public void Map<TResult>(Field<TResult> destination, Func<TValue, TResult> selector)
	{
		MathGuard.ThrowIfNull(destination);
		MathGuard.ThrowIfNull(selector);

		MathGuard.ThrowIfDimensionsMismatch((destination.Width, destination.Height), (Width, Height), nameof(destination), "Field dimensions must match.");

		var source = Values;
		var target = destination.Values;

		for (var i = 0; i < source.Length; i++) 
			target[i] = selector(source[i]);
	}
	
	/// <summary>Combines corresponding cells of two fields in a new field.</summary>
	/// <typeparam name="TOther">Element type of the other operand.</typeparam>
	/// <typeparam name="TResult">Type of the resulting elements.</typeparam>
	/// <param name="other">Second field with matching dimensions.</param>
	/// <param name="selector">Maps the input cells to the output value.</param>
	public Field<TResult> Zip<TOther, TResult>(Field<TOther> other, Func<TValue, TOther, TResult> selector)
	{
		MathGuard.ThrowIfNull(other);
		MathGuard.ThrowIfNull(selector);

		MathGuard.ThrowIfDimensionsMismatch((other.Width, other.Height), (Width, Height), nameof(other), "Field dimensions must match.");

		var result = new Field<TResult>(Width, Height);

		Zip(other, result, selector);

		return result;
	}
	
	/// <summary>Combines corresponding cells of two fields in the supplied destination.</summary>
	/// <typeparam name="TOther">Element type of the other operand.</typeparam>
	/// <typeparam name="TResult">Type of the resulting elements.</typeparam>
	/// <param name="other">Second field with matching dimensions.</param>
	/// <param name="destination">Storage for the resulting cells.</param>
	/// <param name="selector">Maps the input cells to the output value.</param>
	public void Zip<TOther, TResult>(Field<TOther> other, Field<TResult> destination, Func<TValue, TOther, TResult> selector)
	{
		EnsureSameDimensions(other);
		EnsureSameDimensions(destination);
		
		MathGuard.ThrowIfNull(selector);

		var left = Values;
		var right = other.Values;
		var target = destination.Values;

		for (var i = 0; i < left.Length; i++)
			target[i] = selector(left[i], right[i]);
	}
	
	/// <summary>Invokes the callback once per cell.</summary>
	/// <param name="action">Callback invoked for each cell.</param>
	public void ForEach(Action<TValue> action)
	{
		MathGuard.ThrowIfNull(action);

		foreach (var value in Values) 
			action(value);
	}
	
	/// <summary>Invokes the callback once per cell.</summary>
	/// <param name="action">Callback invoked for each cell.</param>
	public void ForEach(Action<int, int, TValue> action)
	{
		MathGuard.ThrowIfNull(action);

		var values = Values;
		var index = 0;

		for (var y = 0; y < Height; y++)
		for (var x = 0; x < Width; x++)
			action(x, y, values[index++]);
	}
	
	/// <summary>Passes each cell by reference to the callback.</summary>
	/// <param name="action">Callback invoked for each cell.</param>
	public void ForEachRef(FieldRefAction<TValue> action)
	{
		MathGuard.ThrowIfNull(action);

		foreach (ref var value in Values) 
			action(ref value);
	}
	
	/// <summary>Passes each cell by reference to the callback.</summary>
	/// <param name="action">Callback invoked for each cell.</param>
	public void ForEachRef(FieldIndexedRefAction<TValue> action)
	{
		MathGuard.ThrowIfNull(action);

		var values = Values;
		var index = 0;

		for (var y = 0; y < Height; y++)
		for (var x = 0; x < Width; x++)
			action(x, y, ref values[index++]);
	}
	
	/// <summary>Computes each cell from its column and row in parallel. The callback must support concurrent calls.</summary>
	/// <param name="generator">Computes a value from the column and row.</param>
	/// <param name="options">Parallel execution options, including cancellation and concurrency limits.</param>
	public void GenerateParallel(Func<int, int, TValue> generator, ParallelOptions? options = null)
	{
		MathGuard.ThrowIfNull(generator);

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
	
	/// <summary>Replaces each cell with the result of the transformation in parallel. The callback must support concurrent calls.</summary>
	/// <param name="transform">Computes the replacement value for a cell.</param>
	/// <param name="options">Parallel execution options, including cancellation and concurrency limits.</param>
	public void TransformParallel(Func<TValue, TValue> transform, ParallelOptions? options = null)
	{
		MathGuard.ThrowIfNull(transform);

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
	
	/// <summary>Projects each cell to a result value in the supplied destination in parallel. The callback must support concurrent calls.</summary>
	/// <typeparam name="TResult">Type of the resulting elements.</typeparam>
	/// <param name="destination">Storage for the resulting cells.</param>
	/// <param name="selector">Maps the input cells to the output value.</param>
	/// <param name="options">Parallel execution options, including cancellation and concurrency limits.</param>
	public void MapParallel<TResult>(Field<TResult> destination, Func<TValue, TResult> selector, ParallelOptions? options = null)
	{
		EnsureSameDimensions(destination);
		
		MathGuard.ThrowIfNull(selector);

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
	
	/// <summary>Combines corresponding cells of two fields in the supplied destination in parallel. The callback must support concurrent calls.</summary>
	/// <typeparam name="TOther">Element type of the other operand.</typeparam>
	/// <typeparam name="TResult">Type of the resulting elements.</typeparam>
	/// <param name="other">Second field with matching dimensions.</param>
	/// <param name="destination">Storage for the resulting cells.</param>
	/// <param name="selector">Maps the input cells to the output value.</param>
	/// <param name="options">Parallel execution options, including cancellation and concurrency limits.</param>
	public void ZipParallel<TOther, TResult>(Field<TOther> other, Field<TResult> destination, Func<TValue, TOther, TResult> selector, ParallelOptions? options = null)
	{
		EnsureSameDimensions(other);
		EnsureSameDimensions(destination);
		
		MathGuard.ThrowIfNull(selector);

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
		MathGuard.ThrowIfNull(other, paramName);

		MathGuard.ThrowIfDimensionsMismatch((other.Width, other.Height), (Width, Height), paramName, "Field dimensions must match.");
	}
}