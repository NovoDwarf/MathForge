using MathForge.Fields;
using MathForge.Graphics.Colors;
using MathForge.Numerics.Scalars;
using MathForge.Numerics.Exceptions;

namespace MathForge.Graphics.Imaging.Bitmaps;

/// <summary>Stores a bitmap as four equal-sized fields of normalized channel values.</summary>
public sealed class RgbaBitmap : IDisposable
{
	/// <summary>Combines four equally sized channel fields into a disposable bitmap.</summary>
	public RgbaBitmap(Field<NormalizedFloat> r, Field<NormalizedFloat> g, Field<NormalizedFloat> b, Field<NormalizedFloat> a)
	{
		MathGuard.ThrowIfNull(r);
		MathGuard.ThrowIfNull(g);
		MathGuard.ThrowIfNull(b);
		MathGuard.ThrowIfNull(a);

		MathGuard.ThrowIfDimensionsMismatch((g.Width, g.Height), (r.Width, r.Height), null, "All channels must have the same dimensions.");
		MathGuard.ThrowIfDimensionsMismatch((b.Width, b.Height), (r.Width, r.Height), null, "All channels must have the same dimensions.");
		MathGuard.ThrowIfDimensionsMismatch((a.Width, a.Height), (r.Width, r.Height), null, "All channels must have the same dimensions.");

		R = r;
		G = g;
		B = b;
		A = a;
	}

	/// <summary>Gets the field containing the red channel.</summary>
	public Field<NormalizedFloat> R { get; }
	/// <summary>Gets the field containing the green channel.</summary>
	public Field<NormalizedFloat> G { get; }
	/// <summary>Gets the field containing the blue channel.</summary>
	public Field<NormalizedFloat> B { get; }
	/// <summary>Gets the field containing the alpha channel.</summary>
	public Field<NormalizedFloat> A { get; }

	/// <summary>Gets the horizontal extent.</summary>
	public int Width => R.Width;
	/// <summary>Gets the vertical extent.</summary>
	public int Height => R.Height;

	/// <summary>Writes all four color channels at the given pixel coordinates.</summary>
	public void SetPixel(int x, int y, ColorF color)
	{
		R[x, y] = color.R;
		G[x, y] = color.G;
		B[x, y] = color.B;
		A[x, y] = color.A;
	}

	/// <summary>Reads all four channels at the given pixel coordinates.</summary>
	public ColorF GetPixel(int x, int y) 
		=> new(R[x, y], G[x, y], B[x, y], A[x, y]);

	/// <summary>Disposes the four fields that back the bitmap.</summary>
	public void Dispose()
	{
		R.Dispose();
		G.Dispose();
		B.Dispose();
		A.Dispose();
	}
}