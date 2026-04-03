using System.Text;
using System.Text.Json;
using global::RabbitMQ.Client;
using RabbitMQ.Shared.Configuration;

namespace RabbitMQ.Shared.Connection;

/// <summary>
/// Factory that creates a configured RabbitMQ connection and channel,
/// and declares the exchange + queue with proper binding.
/// </summary>
public sealed class RabbitMQConnectionManager : IAsyncDisposable
{
    private readonly RabbitMQSettings _settings;
    private IConnection? _connection;
    private IChannel? _channel;

    public RabbitMQConnectionManager(RabbitMQSettings settings)
    {
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    /// <summary>
    /// Opens the connection and channel, declares exchange, queue, and binding.
    /// </summary>
    public async Task<IChannel> InitializeAsync(CancellationToken cancellationToken = default)
    {
        var factory = new ConnectionFactory
        {
            HostName = _settings.HostName,
            Port = _settings.Port,
            UserName = _settings.UserName,
            Password = _settings.Password,
            VirtualHost = _settings.VirtualHost
        };

        _connection = await factory.CreateConnectionAsync(cancellationToken);
        _channel = await _connection.CreateChannelAsync(cancellationToken: cancellationToken);

        // Declare a durable direct exchange
        await _channel.ExchangeDeclareAsync(
            exchange: _settings.ExchangeName,
            type: ExchangeType.Direct,
            durable: true,
            autoDelete: false,
            cancellationToken: cancellationToken);

        // Declare a durable queue
        await _channel.QueueDeclareAsync(
            queue: _settings.QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            cancellationToken: cancellationToken);

        // Bind queue to exchange
        await _channel.QueueBindAsync(
            queue: _settings.QueueName,
            exchange: _settings.ExchangeName,
            routingKey: _settings.RoutingKey,
            cancellationToken: cancellationToken);

        return _channel;
    }

    public IChannel Channel => _channel ?? throw new InvalidOperationException("Call InitializeAsync first.");

    public async ValueTask DisposeAsync()
    {
        if (_channel is not null)
        {
            await _channel.CloseAsync();
            _channel.Dispose();
        }
        if (_connection is not null)
        {
            await _connection.CloseAsync();
            _connection.Dispose();
        }
    }
}
