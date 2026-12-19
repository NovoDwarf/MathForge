using MathForge.LinearAlgebra.Vectors;
using MathForge.Physics.Mechanics;
using MathForge.Physics.Quantities;

namespace MathForge.Maui.Views.Modules;

public sealed class PhysicsPage : ContentPage
{
    public PhysicsPage()
    {
        Title = "Physics";
        var time = new Entry { Text = "2", Keyboard = Keyboard.Numeric };
        var result = new Label();
        var button = new Button { Text = "Рассчитать" };
        button.Clicked += (_, _) =>
        {
            if (!double.TryParse(time.Text, out var seconds) || !double.IsFinite(seconds) || seconds < 0 || seconds > 10000)
            {
                result.Text = "Введите время от 0 до 10000 секунд.";
                return;
            }
            var initial = new KinematicState(new Double3(0, 0, 0), new Double3(0, 0, 0));
            var state = ConstantAccelerationMotion.Evaluate(initial, new Double3(0, -9.81, 0), new Duration(seconds));
            result.Text = $"Высота относительно начальной: {state.Position.Y:F2} м\nСкорость: {state.Velocity.Y:F2} м/с";
        };
        Content = new VerticalStackLayout { Padding = 16, Spacing = 12, Children = { new Label { Text = "Падение из состояния покоя, ускорение −9,81 м/с². Время, с:" }, time, button, result } };
    }
}
