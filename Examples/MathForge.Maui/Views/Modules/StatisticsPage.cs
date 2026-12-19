using System.Globalization;
using MathForge.Statistics.Descriptive;

namespace MathForge.Maui.Views.Modules;

public sealed class StatisticsPage : ContentPage
{
    public StatisticsPage()
    {
        Title = "Statistics";
        var input = new Editor { Text = "1 2 3 4 5", AutoSize = EditorAutoSizeOption.TextChanges };
        var result = new Label();
        var button = new Button { Text = "Рассчитать" };
        button.Clicked += (_, _) =>
        {
            var parts = (input.Text ?? string.Empty).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            var values = new List<double>(parts.Length);
            foreach (var part in parts)
            {
                if (!double.TryParse(part, NumberStyles.Float, CultureInfo.CurrentCulture, out var number) || !double.IsFinite(number))
                {
                    result.Text = "Введите конечные числа через пробел.";
                    return;
                }
                values.Add(number);
            }

            if (values.Count < 2)
            {
                result.Text = "Введите не менее двух чисел.";
                return;
            }

            var summary = FiveNumberSummary.Calculate(values);
            result.Text = $"Минимум: {summary.min}\nМедиана: {summary.median}\nМаксимум: {summary.max}\nQ1: {summary.q1}\nQ3: {summary.q3}";
        };
        Content = new ScrollView { Content = new VerticalStackLayout { Padding = 16, Spacing = 12, Children = { new Label { Text = "Числа через пробел" }, input, button, result } } };
    }
}
