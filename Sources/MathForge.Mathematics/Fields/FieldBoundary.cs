using System.Runtime.CompilerServices;

namespace MathForge.Fields;

internal static class FieldBoundary
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int Clamp(int index, int length)
		=> Math.Clamp(index, 0, length - 1);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int Wrap(int index, int length)
	{
		var result = index % length;

		return result < 0 ? result + length : result;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int Mirror(int index, int length)
	{
		if (length == 1)
			return 0;

		var period = 2L * (length - 1);
		var position = index % period;

		if (position < 0)
			position += period;

		return (int)(position < length ? position : period - position);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int Reflect(int index, int length)
	{
		var period = 2L * length;
		var position = index % period;

		if (position < 0)
			position += period;

		return (int)(position < length ? position : period - position - 1);
	}
}