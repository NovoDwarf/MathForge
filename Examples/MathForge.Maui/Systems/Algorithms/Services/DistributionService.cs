
using Distribution = MathForge.Core.MathEntity;
using MathForge.Distributions.Univariate.Discrete.Binomial;
using MathForge.Maui.Views.Modules.Probability.Distributions;
using MathForge.Maui.ViewModels.Probability.Distributions;

namespace MathForge.Maui.Systems.Algorithms.Services;

public sealed class DistributionService
{
	private readonly Dictionary<Type, object> _viewModels = [];

	public DistributionService()
	{
		Distributions = typeof(BernoulliDistribution<,>)
		                .Assembly
		                .GetTypes()
		                .Where(t => !t.IsAbstract && t.IsGenericTypeDefinition && typeof(Distribution).IsAssignableFrom(t))
		                .Select(t => t.GetGenericArguments().Length == 1
			                ? t.MakeGenericType(typeof(double))
			                : t.MakeGenericType(typeof(int), typeof(double)))
		                .Where(t => t.GetConstructor(Type.EmptyTypes) != null)
		                .Select(t => (Distribution)Activator.CreateInstance(t)!)
		                .ToList();

		Initialize(Distributions);
	}

	public IEnumerable<Distribution> Distributions { get; }

	public Task OpenAsync(Distribution distribution)
	{
		var distType = distribution.GetType();

		if (!_viewModels.TryGetValue(distType, out var viewModel))
			throw new InvalidOperationException($"DistributionViewModel for {distType.Name} not initialized");

		var page = new DistributionPage
		{
			BindingContext = viewModel
		};

		return Shell.Current.Navigation.PushAsync(page);
	}

	private void Initialize(IEnumerable<Distribution> distributions)
	{
		_viewModels.Clear();

		foreach (var distribution in distributions)
		{
			var distType = distribution.GetType();

			if (_viewModels.ContainsKey(distType))
				continue;

			var vmType = typeof(DistributionViewModel<>).MakeGenericType(distType);
			var viewModel = Activator.CreateInstance(vmType, distribution);

			_viewModels[distType] = viewModel!;
		}
	}
}