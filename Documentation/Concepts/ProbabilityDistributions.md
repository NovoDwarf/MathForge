# Probability distributions

A distribution specifies possible outcomes and the probability of events involving them. MathForge.Probability represents theoretical laws and their distribution-specific numerical operations. MathForge.Statistics describes observed samples; the two are distinct.

## Probability operations

| Operation | Mathematical meaning |
| --- | --- |
| ProbabilityMass | Probability that a discrete random variable equals a specified outcome. |
| ProbabilityDensity | Density of a continuous law; integrate it over an interval to obtain probability. |
| CumulativeDistribution | Probability that the random variable is less than or equal to a threshold, F(x). |
| SurvivalFunction | Probability that it is greater than a threshold, 1 - F(x). |
| Quantile | A threshold corresponding to a cumulative probability; discrete laws may have jumps. |
| Sample | Generate an observation using a random source. |

Not every distribution implements every capability. Consult its interfaces, support and parameterization.

## Creating a law

Use typed constructors to make the parameterization explicit. A continuous scalar law such as `NormalDistribution<double>` accepts parameters as `double`; `PoissonDistribution<int, double>` separates the integer outcome from the floating-point rate and probabilities. Creation validates the parameter domain. To use different parameters, construct a new distribution. Characteristic interfaces (moments, entropy, quantiles, support and hazard) express the mathematical operations implemented by a law; they are not interchangeable with sample statistics.

## Domains and parameters

Distribution parameters belong to a parameter domain: for example, the normal standard deviation must be finite and positive. Outcomes belong to the distribution's support. These are different domains: a threshold outside the support may still have a valid cumulative probability of zero or one.

A probability belongs to the closed interval [0, 1]. Some algorithms require the open interval (0, 1) to avoid singular endpoint calculations. For discrete distributions, the outcome type and the probability scalar type may differ.

## Tail evaluation and quantiles

In the upper tail, subtracting a rounded CDF from one can lose the small tail probability entirely. Prefer a distribution's survival function when calculating upper-tail probabilities. Use logarithmic variants when a law provides them and probabilities are too small to represent reliably in ordinary arithmetic.

Quantile calculations may involve root finding or discrete search. Boundary behavior depends on the law and the applicable result domain. Verify the inverse relation within an appropriate numerical tolerance rather than testing exact floating-point equality.

The [probability-law guide](../guides/ProbabilityLaw.md) demonstrates a normal distribution, upper-tail probability and sampling.
