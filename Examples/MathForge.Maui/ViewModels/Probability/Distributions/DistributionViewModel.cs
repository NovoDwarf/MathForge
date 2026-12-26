using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MathForge.Random.Generators.RotateMultiply;
using MathForge.Core.Resources;
using Distribution = MathForge.Core.MathEntity;
using MathForge.Distributions.Univariate.Discrete.Binomial;
using MathForge.Maui.Core.ViewModels;
using MathForge.Maui.Systems.Algorithms.Services;
using MathForge.Maui.Systems.Hosting.Services;
using MathForge.Maui.Views.Modules.Probability.Distributions;
using MathForge.Random.Abstractions;
using MathForge.Resources;
using Microsoft.Extensions.Logging;
using ParameterViewModel = MathForge.Maui.ViewModels.Common.ParameterViewModel;

namespace MathForge.Maui.ViewModels.Probability.Distributions;

public partial class DistributionViewModel : DistributionViewModel<BernoulliDistribution<int, double>>
{
    public DistributionViewModel(BernoulliDistribution<int, double> distribution) : base(distribution)
    {

    }
}

public partial class DistributionViewModel<TDistribution> : BaseViewModel, IHasDistribution
where TDistribution : Distribution
{
    private readonly ILogger<DistributionViewModel> _logger;
    private readonly ParameterService _parameterService;

    public DistributionViewModel(TDistribution distribution)
    {
        _logger = InjectionService.Resolve<ILogger<DistributionViewModel>>();
        _parameterService = InjectionService.Resolve<ParameterService>();
        Distribution = distribution;

        LoadParameters();

        DistributionChanged?.Invoke(Distribution);
    }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Name))]
    [NotifyPropertyChangedFor(nameof(Description))]
    [NotifyPropertyChangedFor(nameof(Type))]
    [NotifyPropertyChangedFor(nameof(SubType))]
    [NotifyPropertyChangedFor(nameof(Expected))]
    [NotifyPropertyChangedFor(nameof(Mean))]
    public partial Distribution Distribution { get; private set; }

    public ObservableCollection<ParameterViewModel> Parameters { get; } = [];


    public string Name => Distributions_Resources.ResourceManager.GetString("Distribution_" + Distribution.GetType().Name.Split((char)96)[0].Replace("Distribution", "") + "_Name") ?? Distribution.GetType().Name.Split((char)96)[0].Replace("Distribution", "");
    public string Description => Distributions_Resources.ResourceManager.GetString("Distribution_" + Distribution.GetType().Name.Split((char)96)[0].Replace("Distribution", "") + "_Desc") ?? string.Empty;

    public string Type => Distribution.Name;
    public string SubType => Distribution.Name;

    public double Expected => Mean;
    public double Mean => Distribution.Characteristic(nameof(Mean));
    public double Median => Distribution.Characteristic(nameof(Median));
    public double Mode => Distribution.Characteristic(nameof(Mode));
    public double Variance => Distribution.Characteristic(nameof(Variance));
    public double Skewness => Distribution.Characteristic(nameof(Skewness));
    public double Kurtosis => Distribution.Characteristic(nameof(Kurtosis));
    public double StandardDeviation => Distribution.Characteristic(nameof(StandardDeviation));
    public double Minimum => Distribution.Characteristic(nameof(Minimum));
    public double Maximum => Distribution.Characteristic(nameof(Maximum));

    [ObservableProperty]
    public partial double Value { get; private set; }

    private readonly IRandom _random = new RomuTrio();

    [ObservableProperty]
    public partial double Input { get; set; } = 0.5;

    [ObservableProperty]
    public partial string CalculationResult { get; private set; } = string.Empty;

    [RelayCommand]
    private void CalculateDensity() => Calculate(Distribution.ProbabilityDensity);

    [RelayCommand]
    private void CalculateCumulative() => Calculate(Distribution.CumulativeDistribution);

    [RelayCommand]
    private void CalculateQuantile() => Calculate(Distribution.Quantile);

    private void Calculate(Func<double, double> operation)
    {
        try
        {
            CalculationResult = operation(Input).ToString(System.Globalization.CultureInfo.CurrentCulture);
        }
        catch (Exception ex)
        {
            CalculationResult = ex.Message;
            _logger.LogError(ex, "Error calculating distribution function");
        }
    }


    public event Action<Distribution>? DistributionChanged;

    [RelayCommand]
    private async Task Sample()
    {
        try
        {
            SetParameters();

            Value = Distribution.Sample(_random);

            RefreshParameters();
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync("Ошибка", ex.Message, "ОК");
            _logger.LogError(ex, "Error distributing value");
        }
    }

    [RelayCommand]
    private async Task ApplyParameters()
    {
        try
        {
            SetParameters();
            RefreshParameters();
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync("Ошибка", ex.Message, "ОК");
            _logger.LogError(ex, "Error applying distribution parameters");
        }
    }

    private void SetParameters()
    {
        var paramArray = new object[Parameters.Count];

        for (var index = 0; index < Parameters.Count; index++)
        {
            var parameter = Parameters[index];
            var text = Convert.ToString(parameter.Value, System.Globalization.CultureInfo.CurrentCulture) ?? string.Empty;
            paramArray[index] = parameter.DataType == typeof(double[])
                ? text.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Select(value => double.Parse(value, System.Globalization.CultureInfo.CurrentCulture)).ToArray()
                : Convert.ChangeType(text, parameter.DataType!, System.Globalization.CultureInfo.CurrentCulture);
        }

        var updated = (Distribution)Activator.CreateInstance(Distribution.GetType())!;
        updated.Set(paramArray);
        Distribution = updated;
        DistributionChanged?.Invoke(Distribution);
    }

    private void RefreshParameters()
    {
        OnPropertyChanged(nameof(Expected));
        OnPropertyChanged(nameof(Mean));
        OnPropertyChanged(nameof(Median));
        OnPropertyChanged(nameof(Mode));
        OnPropertyChanged(nameof(Variance));
        OnPropertyChanged(nameof(Skewness));
        OnPropertyChanged(nameof(Kurtosis));
        OnPropertyChanged(nameof(StandardDeviation));
        OnPropertyChanged(nameof(Minimum));
        OnPropertyChanged(nameof(Maximum));
    }

    private void LoadParameters()
    {
        var parameters = _parameterService.GetParameters(Distribution);

        foreach (var param in parameters)
        {
            Parameters.Add(param);
        }

        RefreshParameters();
    }
}
