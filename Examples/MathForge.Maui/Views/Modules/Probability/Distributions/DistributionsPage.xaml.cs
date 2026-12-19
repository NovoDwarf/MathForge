using MathForge.Maui.ViewModels.Probability;

namespace MathForge.Maui.Views.Modules.Probability.Distributions;

public partial class DistributionsPage : ContentPage
{
    public DistributionsPage(DistributionsViewModel viewModel)
    {
        BindingContext = viewModel;
        InitializeComponent();
    }
}
