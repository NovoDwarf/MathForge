
using Distribution = MathForge.Core.MathEntity;
using MathForge.Maui.ViewModels.Probability.Distributions;

namespace MathForge.Maui.Views.Modules.Probability.Distributions;

public interface IHasDistribution
{
	public Distribution Distribution { get; }

	public event Action<Distribution>? DistributionChanged;
}

public partial class DistributionPage : ContentPage
{
	private IHasDistribution ViewModel => (IHasDistribution)BindingContext;
	private DistributionPlotViewModel? _plotViewModel;

	public DistributionPage()
	{
		InitializeComponent();
	}

    private bool _wideLayout;

    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);
        var wide = width >= 1000;
        if (wide == _wideLayout)
            return;

        _wideLayout = wide;
        WorkspaceGrid.ColumnDefinitions = wide
            ? new ColumnDefinitionCollection { new ColumnDefinition(GridLength.Star), new ColumnDefinition(new GridLength(2, GridUnitType.Star)) }
            : new ColumnDefinitionCollection { new ColumnDefinition(GridLength.Star) };
        Grid.SetColumn(GraphsPanel, wide ? 1 : 0);
        Grid.SetRow(GraphsPanel, wide ? 0 : 1);
    }

	protected override void OnAppearing()
	{
		base.OnAppearing();

		if (PlotView.BindingContext is not DistributionPlotViewModel plotVm)
			return;

		_plotViewModel = plotVm;
		_plotViewModel.Subscribe(ViewModel);
	}

	protected override void OnDisappearing()
	{
		base.OnDisappearing();

		_plotViewModel?.Unsubscribe();
	}
}