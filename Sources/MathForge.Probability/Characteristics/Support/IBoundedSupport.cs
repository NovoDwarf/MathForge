namespace MathForge.Characteristics.Support;

/// <summary>Describes support with both a lower and an upper bound.</summary>
/// <typeparam name="T">Numeric type used to represent the distribution values.</typeparam>
public interface IBoundedSupport<T> : ILowerBoundedSupport<T>, IUpperBoundedSupport<T>;