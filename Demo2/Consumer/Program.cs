using System.Text;
using System.Text.Json;
using Demo1.Models;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

var configuration = JsonSerializer.Deserialize<RabbitMQConfiguration>(
    await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "appsettings.json")))
    ?? throw new InvalidOperationException("Impossible de lire la configuration RabbitMQ.");
var settings = configuration.RabbitMQ;

var factory = new ConnectionFactory
{
    HostName = settings.HostName,
    Port = settings.Port,
    UserName = settings.UserName,
    Password = settings.Password,
    VirtualHost = settings.VirtualHost
};
await using var connection = await factory.CreateConnectionAsync();
await using var channel = await connection.CreateChannelAsync();

await channel.ExchangeDeclareAsync(
    exchange: settings.ExchangeName,
    type: ExchangeType.Direct,
    durable: true);
await channel.QueueDeclareAsync(
    queue: settings.QueueName,
    durable: true,
    exclusive: false,
    autoDelete: false);
await channel.QueueBindAsync(
    queue: settings.QueueName,
    exchange: settings.ExchangeName,
    routingKey: settings.RoutingKey);

var consumer = new AsyncEventingBasicConsumer(channel);
consumer.ReceivedAsync += (_, eventArgs) =>
{
    var body = eventArgs.Body.ToArray();
    var message = JsonSerializer.Deserialize<Message>(Encoding.UTF8.GetString(body));

    if (message is not null)
    {
        Console.WriteLine(
            $"[{message.DateEnvoi:HH:mm:ss}] {message.Utilisateur.Nom} : {message.Contenu}");
    }

    return Task.CompletedTask;
};

await channel.BasicConsumeAsync(
    queue: settings.QueueName,
    autoAck: true,
    consumer: consumer);

Console.WriteLine("En attente de messages... (Ctrl+C pour quitter)");
await Task.Delay(Timeout.Infinite);

public sealed class RabbitMQConfiguration
{
    public RabbitMQSettings RabbitMQ { get; set; } = new();
}

public sealed class RabbitMQSettings
{
    public string HostName { get; set; } = "localhost";
    public int Port { get; set; } = 5672;
    public string UserName { get; set; } = "guest";
    public string Password { get; set; } = "guest";
    public string VirtualHost { get; set; } = "/";
    public string ExchangeName { get; set; } = string.Empty;
    public string QueueName { get; set; } = string.Empty;
    public string RoutingKey { get; set; } = string.Empty;
}
