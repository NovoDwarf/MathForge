namespace MathForge.Noise.Fractal;

/// <summary>Selects how each noise octave contributes to the sum.</summary>
public enum FractalType
{
	/// <summary>Adds signed octaves as fractional Brownian motion.</summary>
	FBM,
	/// <summary>Builds rounded features from the absolute octave values.</summary>
	Billow,
	/// <summary>Inverts absolute octave values to emphasize ridges.</summary>
	Ridged,
	/// <summary>Accumulates the magnitudes of individual noise octaves.</summary>
	Turbulence
}