using MathForge.Random.Generators.RotateMultiply;

namespace MathForge.Maui.Views.Modules;

public sealed class RandomPage : ContentPage
{
    public RandomPage()
    {
        Title = "Random";
        var seed = new Entry { Placeholder = "Seed", Text = "42", Keyboard = Keyboard.Numeric };
        var result = new Label();
        var button = new Button { Text = "Сгенерировать" };
        button.Clicked += (_, _) =>
        {
            if (!ulong.TryParse(seed.Text, out var value))
            {
                result.Text = "Введите неотрицательное целое seed.";
                return;
            }

            var generator = new RomuTrio(value);
            result.Text = string.Join(Environment.NewLine, Enumerable.Range(0, 10).Select(_ => generator.NextUInt64()));
        };
        Content = new ScrollView { Content = new VerticalStackLayout { Padding = 16, Spacing = 12, Children = { new Label { Text = "RomuTrio: десять чисел для заданного seed" }, seed, button, result } } };
    }
}
