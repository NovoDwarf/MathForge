using MathForge.Graphs.Edges;
using MathForge.Graphs.Representations;
using MathForge.Graphs.Traversal;

namespace MathForge.Maui.Views.Modules;

public sealed class GraphsPage : ContentPage
{
    public GraphsPage()
    {
        Title = "Graphs";
        var cycle = new Switch();
        var result = new Label();
        var button = new Button { Text = "Упорядочить" };
        button.Clicked += (_, _) =>
        {
            var graph = new DirectedGraph<string>();
            graph.AddEdge("A", "B");
            graph.AddEdge("A", "C");
            graph.AddEdge("B", "D");
            graph.AddEdge("C", "D");
            if (cycle.IsToggled)
            {
                graph.AddEdge("D", "A");
            }
            var order = TopologicalSort.Sort<string, Edge<string>>(graph);
            result.Text = order.IsAcyclic ? string.Join(" → ", order.Order) : "В графе обнаружен цикл.";
        };
        Content = new VerticalStackLayout { Padding = 16, Spacing = 12, Children = { new Label { Text = "Топологическая сортировка: A → B, A → C, B → D, C → D" }, new Label { Text = "Добавить ребро D → A" }, cycle, button, result } };
    }
}
