namespace MathForge.Distributions.Univariate.Discrete.Panjer;

/// <summary>Identifies the counting law determined by the Panjer recurrence coefficients.</summary>
public enum PanjerFamily
{
	/// <summary>All probability is concentrated at zero.</summary>
	Degenerate,
	/// <summary>A Poisson count with zero recurrence slope.</summary>
	Poisson,
	/// <summary>A bounded binomial count.</summary>
	Binomial,
	/// <summary>A negative binomial count with positive recurrence slope.</summary>
	NegativeBinomial
}