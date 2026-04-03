namespace RabbitMQ.Shared.Configuration;

/// <summary>
/// Configuration POCO mapped from appsettings.json section "RabbitMQ".
/// </summary>
public sealed class RabbitMQSettings
{
    public string HostName { get; set; } = "localhost";
    public int Port { get; set; } = 5672;
    public string UserName { get; set; } = "guest";
    public string Password { get; set; } = "guest";
    public string VirtualHost { get; set; } = "/";
    public string ExchangeName { get; set; } = "demo_exchange";
    public string QueueName { get; set; } = "demo_queue";
    public string RoutingKey { get; set; } = "demo.key";
}
