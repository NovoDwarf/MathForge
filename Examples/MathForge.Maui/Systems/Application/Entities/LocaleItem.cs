using CommunityToolkit.Mvvm.ComponentModel;

namespace MathForge.Maui.Systems.Application.Entities;

public partial class LocaleItem(string cultureCode, string displayName) : ObservableObject
{
	public string CultureCode { get; init; } = cultureCode;
	public string DisplayName { get; init; } = displayName;

	public override string ToString()
	{
		return DisplayName;
	}
}