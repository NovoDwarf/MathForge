namespace MathForge.Sampling;

public interface ISampler<TPoint>
{
	public IEnumerable<TPoint> Generate();
}