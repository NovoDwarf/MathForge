using MathForge.Fields;
using MathForge.Graphics.Colors;
using MathForge.Numerics.Scalars;
using MathForge.Numerics.Exceptions;

namespace MathForge.Graphics.Imaging.Bitmaps;

public sealed class RgbaBitmap : IDisposable
{
	public RgbaBitmap(Field<NormalizedFloat> r, Field<NormalizedFloat> g, Field<NormalizedFloat> b, Field<NormalizedFloat> a)
	{
		ArgumentNullException.ThrowIfNull(r);
		ArgumentNullException.ThrowIfNull(g);
		ArgumentNullException.ThrowIfNull(b);
		ArgumentNullException.ThrowIfNull(a);

		MathGuard.ThrowIfDimensionsMismatch((g.Width, g.Height), (r.Width, r.Height), null, "All channels must have the same dimensions.");
		MathGuard.ThrowIfDimensionsMismatch((b.Width, b.Height), (r.Width, r.Height), null, "All channels must have the same dimensions.");
		MathGuard.ThrowIfDimensionsMismatch((a.Width, a.Height), (r.Width, r.Height), null, "All channels must have the same dimensions.");

		R = r;
		G = g;
		B = b;
		A = a;
	}

	public Field<NormalizedFloat> R { get; }
	public Field<NormalizedFloat> G { get; }
	public Field<NormalizedFloat> B { get; }
	public Field<NormalizedFloat> A { get; }

	public int Width => R.Width;
	public int Height => R.Height;

	public void SetPixel(int x, int y, ColorF color)
	{
		R[x, y] = color.R;
		G[x, y] = color.G;
		B[x, y] = color.B;
		A[x, y] = color.A;
	}

	public ColorF GetPixel(int x, int y) 
		=> new(R[x, y], G[x, y], B[x, y], A[x, y]);

	public void Dispose()
	{
		R.Dispose();
		G.Dispose();
		B.Dispose();
		A.Dispose();
	}
}