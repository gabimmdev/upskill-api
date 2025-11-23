using System.Threading.Channels;

namespace UpskillApi.Services;

public record IARequest { public string EntityType { get; init; } = null!; public int EntityId { get; init; } }

public class IAQueue
{
    // Canal ilimitado (unbounded) para a fila em memória
    private readonly Channel<IARequest> _channel = Channel.CreateUnbounded<IARequest>();
    
    public ValueTask Enqueue(IARequest req)
    {
        Console.WriteLine($"[IAQueue] Enfileirando solicitação: Tipo={req.EntityType}, Id={req.EntityId}");
        return _channel.Writer.WriteAsync(req);
    }
    
    public IAsyncEnumerable<IARequest> DequeueAllAsync(CancellationToken ct) => _channel.Reader.ReadAllAsync(ct);
}