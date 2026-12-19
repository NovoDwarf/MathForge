using MathForge.Intervals;
using MathForge.Optimization;
using MathForge.LinearAlgebra.Vectors;

namespace MathForge.Maui.Views.Modules;

public sealed class OptimizationPage : ContentPage
{
    public OptimizationPage()
    {
        Title = "Optimization";
        var input = new Entry { Text = "2", Keyboard = Keyboard.Numeric };
        var result = new Label();
        var button = new Button { Text = "Найти минимум" };
        button.Clicked += (_, _) =>
        {
            if (!double.TryParse(input.Text, out var center) || !double.IsFinite(center) || Math.Abs(center) > 10)
            {
                result.Text = "Введите число от -10 до 10.";
                return;
            }
            var minimum = GoldenSectionSearch.Minimize(x => (x - center) * (x - center), new Interval<double>(-10, 10));
            result.Text = $"x = {minimum.Point:F5}; f(x) = {minimum.Value:F5}; итераций: {minimum.Iterations}";
        };
        Content = new VerticalStackLayout { Padding = 16, Spacing = 12, Children = { new Label { Text = "Минимум (x − a)² на отрезке [−10; 10]. Введите a:" }, input, button, result } };
    }
}
