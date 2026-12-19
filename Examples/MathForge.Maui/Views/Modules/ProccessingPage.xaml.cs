using MathForge.Maui.Systems.Hosting.Interfaces;
using MathForge.Algorithms.Sorting.Exchange;

namespace MathForge.Maui.Views.Modules;

public partial class ProccessingPage : ContentPage, ILightPage
{
	public ProccessingPage()
	{
		InitializeComponent();
	}

	public string Route => "Algorithms/Sorting";

    private void OnSortClicked(object sender, EventArgs e)
    {
        var parts = (Numbers.Text ?? string.Empty).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0 || parts.Length > 100)
        {
            Result.Text = "Введите от 1 до 100 целых чисел через пробел.";
            return;
        }

        var values = new int[parts.Length];
        for (var i = 0; i < parts.Length; i++)
        {
            if (!int.TryParse(parts[i], out values[i]))
            {
                Result.Text = "Введите целые числа через пробел.";
                return;
            }
        }

        var steps = new List<string>();
        var sorter = new BubbleSort<int> { OnStep = step => steps.Add(string.Join(" ", step.Array)) };
        sorter.Sort(values);
        Result.Text = $"Результат: {string.Join(" ", values)}\nОбменов: {steps.Count}\n{string.Join(Environment.NewLine, steps)}";
    }


}