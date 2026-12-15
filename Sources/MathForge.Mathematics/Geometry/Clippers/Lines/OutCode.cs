namespace MathForge.Graphics.Drawings.Entities;

/// <summary>
/// Specifies the position of a point relative to
/// a rectangular clipping region.
/// </summary>
[Flags]
internal enum OutCode : byte
{
	Inside = 0,
	Left = 1 << 0,
	Right = 1 << 1,
	Bottom = 1 << 2,
	Top = 1 << 3
}