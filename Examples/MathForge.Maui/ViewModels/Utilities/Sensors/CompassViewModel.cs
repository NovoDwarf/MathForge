using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MathForge.Maui.Core.ViewModels;
using MathForge.Maui.Systems.Sensors.Services;

namespace MathForge.Maui.ViewModels.Utilities.Sensors;

public sealed partial class CompassViewModel : BaseViewModel
{
	private readonly CompassService _compass;

	public CompassViewModel(CompassService compass)
	{
		_compass = compass;
		StartAsync();
	}

	[ObservableProperty]
	public partial double Heading { get; set; }

	[ObservableProperty]
	public partial string HeadingText { get; set; } = "0°";

	[ObservableProperty]
	public partial bool IsActive { get; set; }

	private async Task StartAsync()
	{
		if (!CompassService.IsSupported)
		{
			await Shell.Current.DisplayAlertAsync("Уведомление", "Магнитометр не поддерживается данным устройством!", "Ок!");
			return;
		}

		_compass.HeadingChanged += OnHeading;
		_compass.Start();
		IsActive = true;
	}

	private void OnHeading(object? sender, double heading)
	{
		MainThread.BeginInvokeOnMainThread(() =>
		{
			Heading = heading;
			HeadingText = $"{Math.Round(heading)}°";
		});
	}

	[RelayCommand]
	private void Stop()
	{
		if (!IsActive)
			return;

		_compass.HeadingChanged -= OnHeading;
		_compass.Stop();
		IsActive = false;
	}
}
