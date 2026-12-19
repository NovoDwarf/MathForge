using System.Collections.ObjectModel;
using System.Reflection;
using LocalizationResourceManager.Maui;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using MathForge.Core.Resources;
using MathForge.Core.Attributes;
using Distribution = MathForge.Core.MathEntity;
using MathForge.Maui.Core.ViewModels;
using MathForge.Maui.Systems.Algorithms.Services;
using MathForge.Maui.Views.Common;
using MathForge.Resources;
using Microsoft.Extensions.Logging;

namespace MathForge.Maui.ViewModels.Probability;

public partial class DistributionsViewModel : BaseViewModel
{
	private readonly ILogger<DistributionsViewModel> _logger;
	private readonly ILocalizationResourceManager _manager;
	private readonly DistributionService _distributionService;

	public ObservableCollection<TreeNodeViewModel> DistributionGroups { get; } = [];

    [ObservableProperty]
    public partial string SearchText { get; set; } = string.Empty;

    public bool NoResults => DistributionGroups.Count == 0;

    partial void OnSearchTextChanged(string value) => LoadAsync();

	public DistributionsViewModel(
		ILogger<DistributionsViewModel> logger,
		ILocalizationResourceManager manager,
		DistributionService distributionService)
	{
		_logger = logger;
		_manager = manager;
		_distributionService = distributionService;

		LoadAsync();
	}

	public void LoadAsync()
	{
		try
		{
			DistributionGroups.Clear();

			var tree = TreeBuilder.Build(
				items: _distributionService.Distributions.Where(item =>
                        string.IsNullOrWhiteSpace(SearchText) ||
                        GetTitle(item).Contains(SearchText.Trim(), StringComparison.CurrentCultureIgnoreCase) ||
                        item.GetType().Name.Contains(SearchText.Trim(), StringComparison.OrdinalIgnoreCase)),
				pathIdSelector: PathSelector,
				titleSelector: GetTitle,
				descriptionSelector: item => Distributions_Resources.ResourceManager.GetString("Distribution_" + item.GetType().Name.Split((char)96)[0].Replace("Distribution", "") + "_Desc"),
				pathTitleSelector: GetGroupTitle,
				options: new TreeBuilderOptions<Distribution>
				{
					DuplicatePolicy = DuplicateLeafPolicy.Ignore,
                    LeafCommandFactory = distribution => new AsyncRelayCommand(() => OnTapped(distribution)),
				}
			);

            if (!string.IsNullOrWhiteSpace(SearchText))
                ExpandGroups(tree);

            foreach (var group in tree)
                DistributionGroups.Add(group);

            OnPropertyChanged(nameof(NoResults));
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "Error while loading distributions");
		}
	}

    private static string GetTitle(Distribution item)
    {
        var name = item.GetType().Name.Split((char)96)[0].Replace("Distribution", "");
        return Distributions_Resources.ResourceManager.GetString("Distribution_" + name + "_Name") ?? name;
    }

    private static string GetGroupTitle(string category) => category switch
    {
        "Univariate" => "Одномерные",
        "Multivariate" => "Многомерные",
        "Continuous" => "Непрерывные",
        "Discrete" => "Дискретные",
        "Finite" => "Конечные",
        "Infinite" => "Бесконечные",
        "Bounded" => "Ограниченные",
        "Semibounded" => "Полуограниченные",
        "Unbounded" => "Неограниченные",
        "Circular" => "Круговые",
        "Bivariate" => "Двумерные",
        "Degenerate" => "Вырожденные",
        _ => category
    };

    private static void ExpandGroups(IEnumerable<TreeNodeViewModel> nodes)
    {
        foreach (var node in nodes)
        {
            node.IsExpanded = true;
            ExpandGroups(node.Children);
        }
    }

	private IReadOnlyList<string> PathSelector(Distribution item)
	{
		return item.GetType().GetCustomAttribute<CategoriesAttribute>()?.Path.Skip(1).ToArray() ?? [];
	}

	private async Task OnTapped(Distribution distribution)
    {
        try
        {
            await _distributionService.OpenAsync(distribution);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Error opening distribution");
            await Shell.Current.DisplayAlertAsync("Ошибка", "Не удалось открыть распределение.", "ОК");
        }
    }
}