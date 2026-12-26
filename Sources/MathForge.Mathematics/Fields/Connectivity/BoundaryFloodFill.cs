using System.Collections;
using MathForge.Fields;
using MathForge.Numerics.Exceptions;

namespace MathForge.Fields.Connectivity;

/// <summary>Collects connected cells reachable from a boundary.</summary>
public static class BoundaryFloodFill
{
    /// <summary>Traverses eligible cells connected to the boundary using the selected neighborhood.</summary>
    public static BitArray Collect(Field<float> field, Func<float, bool> predicate, GridConnectivity connectivity, CancellationToken cancellationToken = default)
    {
        MathGuard.ThrowIfNull(field);
        MathGuard.ThrowIfNull(predicate);
        
        MathGuard.ThrowIfNotDefined(connectivity, MathGuardExceptionKind.OutOfRangeDefault, nameof(connectivity), null);
      
        cancellationToken.ThrowIfCancellationRequested();

        var width = field.Width;
        var height = field.Height;
        var visited = new BitArray(checked(width * height));
        var queue = new Queue<int>();
       
        for (var x = 0; x < width; x++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Enqueue(x, 0);
            Enqueue(x, height - 1);
        }
       
        for (var y = 0; y < height; y++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Enqueue(0, y);
            Enqueue(width - 1, y);
        }
       
        while (queue.TryDequeue(out var index))
        {
            cancellationToken.ThrowIfCancellationRequested();
           
            var x = index % width;
            var y = index / width;
           
            for (var dy = -1; dy <= 1; dy++)
            for (var dx = -1; dx <= 1; dx++)
            {
                if ((dx == 0 && dy == 0) || (connectivity == GridConnectivity.Four && dx != 0 && dy != 0))
                    continue;
               
                var nx = x + dx;
                var ny = y + dy;
               
                if ((uint)nx < (uint)width && (uint)ny < (uint)height)
                    Enqueue(nx, ny);
            }
        }
        return visited;

        void Enqueue(int x, int y)
        {
            var index = y * width + x;

            if (visited[index] || !predicate(field[x, y])) 
                return;
            
            visited[index] = true;
            queue.Enqueue(index);
        }
    }
}
