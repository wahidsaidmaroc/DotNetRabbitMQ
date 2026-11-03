namespace RabbitMQ.Shared.Configuration;

/// <summary>
/// Configuration POCO mapped from appsettings.json section "RabbitMQ".
/// </summary>
public sealed class RabbitMQSettings
{
    public string HostName { get; set; }
    public int Port { get; set; }
    public string UserName { get; set; }
    public string Password { get; set; }
    public string VirtualHost { get; set; } 
    public string ExchangeName { get; set; }
    public string QueueName { get; set; }
    public string RoutingKey { get; set; }
}
