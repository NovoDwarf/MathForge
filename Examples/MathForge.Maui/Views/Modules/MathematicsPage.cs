using MathForge.Intervals;
using MathForge.LinearAlgebra.Vectors;

namespace MathForge.Maui.Views.Modules;

public sealed class MathematicsPage : ContentPage
{
    public MathematicsPage()
    {
        Title = "Mathematics";
        var input = new Entry { Text = "5", Keyboard = Keyboard.Numeric };
        var result = new Label();
        var button = new Button { Text = "Проверить" };
        button.Clicked += (_, _) =>
        {
            if (!double.TryParse(input.Text, out var value) || !double.IsFinite(value))
            {
                result.Text = "Введите конечное число.";
                return;
            }
            var range = new Interval<double>(0, 10, BoundType.Inclusive, BoundType.Inclusive);
            result.Text = range.Contains(value) ? "Число входит в отрезок." : "Число вне отрезка.";
        };
        Content = new VerticalStackLayout { Padding = 16, Spacing = 12, Children = { new Label { Text = "Принадлежность числовому отрезку [0; 10]" }, input, button, result } };
    }
}
