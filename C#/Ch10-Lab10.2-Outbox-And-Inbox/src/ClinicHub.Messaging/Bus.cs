using System.Text.Json;

namespace ClinicHub.Messaging;

/// <summary>What travels on the broker: an id that stays the same on every redelivery, a type and a JSON body.</summary>
public sealed record Message(Guid Id, string Type, string Body)
{
    public static Message For<T>(Guid id, T payload) => new(id, typeof(T).Name, JsonSerializer.Serialize(payload));
    public T Read<T>() => JsonSerializer.Deserialize<T>(Body)!;
}

public interface IMessageBus
{
    Task PublishAsync(Message message);
}

/// <summary>A broker you can switch off, like the real one during its weekly restart.</summary>
public sealed class FakeBroker : IMessageBus
{
    public bool IsDown { get; set; }
    public List<Message> Published { get; } = [];

    public Task PublishAsync(Message message)
    {
        if (IsDown) throw new InvalidOperationException("Broker unreachable");
        Published.Add(message);
        return Task.CompletedTask;
    }
}

/// <summary>The event the Ordering service publishes.</summary>
public sealed record OrderPlaced(Guid OrderId, Guid CustomerId, decimal Total);
