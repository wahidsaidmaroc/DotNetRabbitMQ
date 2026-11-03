namespace RabbitMQ.Shared.Models;

/// <summary>
/// Message envelope exchanged between Producer and Consumer.
/// </summary>
public sealed class MessageEnvelope
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Sender { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
