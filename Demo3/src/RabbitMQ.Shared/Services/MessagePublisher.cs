using System.Text;
using System.Text.Json;
using global::RabbitMQ.Client;
using RabbitMQ.Shared.Configuration;
using RabbitMQ.Shared.Models;

namespace RabbitMQ.Shared.Services;

/// <summary>
/// Serialises a <see cref="MessageEnvelope"/> and publishes it to RabbitMQ.
/// </summary>
public sealed class MessagePublisher
{
    private readonly IChannel _channel;
    private readonly RabbitMQSettings _settings;

    public MessagePublisher(IChannel channel, RabbitMQSettings settings)
    {
        _channel = channel;
        _settings = settings;
    }

    public async Task PublishAsync(MessageEnvelope message, CancellationToken cancellationToken = default)
    {
        var json = JsonSerializer.Serialize(message);
        var body = Encoding.UTF8.GetBytes(json);

        var props = new BasicProperties
        {
            ContentType = "application/json",
            DeliveryMode = DeliveryModes.Persistent,
            MessageId = message.Id.ToString(),
            Timestamp = new AmqpTimestamp(DateTimeOffset.UtcNow.ToUnixTimeSeconds())
        };

        await _channel.BasicPublishAsync(
            exchange: _settings.ExchangeName,
            routingKey: _settings.RoutingKey,
            mandatory: false,
            basicProperties: props,
            body: body,
            cancellationToken: cancellationToken);
    }
}
