using System.Text;
using System.Text.Json;
using Demo1.Models;
using RabbitMQ.Client;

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

Console.Write("Votre nom : ");
var nom = Console.ReadLine();
if (string.IsNullOrWhiteSpace(nom))
{
    Console.WriteLine("Le nom est obligatoire.");
    return;
}

var utilisateur = new Utilisateur { Nom = nom.Trim() };
Console.WriteLine("Écrivez un message (tapez 'exit' pour quitter).");

while (true)
{
    Console.Write("> ");
    var contenu = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(contenu))
        continue;

    if (contenu.Equals("exit", StringComparison.OrdinalIgnoreCase))
        break;

    var message = new Message
    {
        Utilisateur = utilisateur,
        Contenu = contenu,
        DateEnvoi = DateTimeOffset.Now
    };

    var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));
    await channel.BasicPublishAsync(
        exchange: settings.ExchangeName,
        routingKey: settings.RoutingKey,
        body: body);

    Console.WriteLine("Message envoyé.");
}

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
