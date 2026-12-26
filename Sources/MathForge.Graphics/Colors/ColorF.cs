using MathForge.Numerics.Scalars;

namespace MathForge.Graphics.Colors;

/// <summary>Stores normalized red, green, blue and alpha channels.</summary>
/// <param name="R">Normalized red intensity.</param>
/// <param name="G">Normalized green intensity.</param>
/// <param name="B">Normalized blue intensity.</param>
/// <param name="A">Opacity from transparent zero to opaque one.</param>
public readonly record struct ColorF(NormalizedFloat R, NormalizedFloat G, NormalizedFloat B, NormalizedFloat A)
{
	/// <summary>Creates an opaque color from three normalized channels.</summary>
	public ColorF(NormalizedFloat r, NormalizedFloat g, NormalizedFloat b) : this(r, g, b, NormalizedFloat.One) { }

	/// <summary>Returns transparent black with all four channels set to zero.</summary>
	public static ColorF Transparent => new(0f, 0f, 0f, 0f);
	
	/// <summary>Returns opaque black.</summary>
	public static ColorF Black => new(0f, 0f, 0f, 1f);
	
	/// <summary>Returns opaque white.</summary>
	public static ColorF White => new(1f, 1f, 1f, 1f);
	
	/// <summary>Returns opaque red.</summary>
	public static ColorF Red => new(1f, 0f, 0f, 1f);
	/// <summary>Returns opaque green.</summary>
	public static ColorF Green => new(0f, 1f, 0f, 1f);
	
	/// <summary>Returns opaque blue.</summary>
	public static ColorF Blue => new(0f, 0f, 1f, 1f);
	
	/// <summary>Returns opaque yellow.</summary>
	public static ColorF Yellow => new(1f, 1f, 0f, 1f);
	
	/// <summary>Returns opaque cyan.</summary>
	public static ColorF Cyan => new(0f, 1f, 1f, 1f);
	
	/// <summary>Returns opaque magenta.</summary>
	public static ColorF Magenta => new(1f, 0f, 1f, 1f);
}