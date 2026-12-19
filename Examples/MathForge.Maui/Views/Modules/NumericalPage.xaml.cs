using MathForge.Maui.Systems.Hosting.Interfaces;
using MathForge.Numerical.NumberTheory;

namespace MathForge.Maui.Views.Modules;

public partial class NumericalPage : ContentPage, ILightPage
{
	public NumericalPage()
	{
		InitializeComponent();
	}

	public string Route => "Algorithms/Functions";

	private void OnCalculateClicked(object sender, EventArgs e)
	{
		if (!ulong.TryParse(FirstNumber.Text, out var first) || !ulong.TryParse(SecondNumber.Text, out var second))
		{
			Result.Text = "Введите два неотрицательных целых числа.";
			return;
		}

		Result.Text = $"НОД: {GreatestCommonDivisor.Calculate(first, second)}";
	}

}