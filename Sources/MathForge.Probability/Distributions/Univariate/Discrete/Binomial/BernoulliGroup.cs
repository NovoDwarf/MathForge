using System.Numerics;
using System.Runtime.InteropServices;

namespace MathForge.Distributions.Univariate.Discrete.Binomial;

/// <summary>Independent Bernoulli trials sharing the same success probability.</summary>
/// <param name="Count">Number of trials in the group.</param>
/// <param name="Probability">Success probability of each trial.</param>
[StructLayout(LayoutKind.Sequential)]
public readonly record struct BernoulliGroup<TReal>(int Count, TReal Probability) where TReal : IFloatingPointIeee754<TReal>;
