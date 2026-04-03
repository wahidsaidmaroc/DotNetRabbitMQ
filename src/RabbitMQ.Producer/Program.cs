using Microsoft.Extensions.Configuration;
using RabbitMQ.Shared.Configuration;
using RabbitMQ.Shared.Connection;
using RabbitMQ.Shared.Models;
using RabbitMQ.Shared.Services;

// ── Configuration ──────────────────────────────────────────
var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
    .Build();

var settings = new RabbitMQSettings();
configuration.GetSection("RabbitMQ").Bind(settings);

// ── Connection ─────────────────────────────────────────────
await using var connectionManager = new RabbitMQConnectionManager(settings);
var channel = await connectionManager.InitializeAsync();
var publisher = new MessagePublisher(channel, settings);

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("╔══════════════════════════════════════════════╗");
Console.WriteLine("║       RabbitMQ Producer — .NET 10            ║");
Console.WriteLine("║  Tapez un message puis Entrée pour envoyer   ║");
Console.WriteLine("║  Tapez 'exit' pour quitter                   ║");
Console.WriteLine("╚══════════════════════════════════════════════╝");
Console.ResetColor();

Console.WriteLine($"Connecté à RabbitMQ {settings.HostName}:{settings.Port}");
Console.WriteLine($"Exchange: {settings.ExchangeName} | Queue: {settings.QueueName} | RoutingKey: {settings.RoutingKey}");
Console.WriteLine();

// ── Boucle d'envoi ─────────────────────────────────────────
while (true)
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.Write("[Producer] > ");
    Console.ResetColor();

    var input = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(input))
        continue;

    if (input.Equals("exit", StringComparison.OrdinalIgnoreCase))
        break;

    var envelope = new MessageEnvelope
    {
        Sender = "Producer-Console",
        Content = input
    };

    await publisher.PublishAsync(envelope);

    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine($"  ✔ Message envoyé [{envelope.Id}] à {envelope.Timestamp:HH:mm:ss.fff}");
    Console.ResetColor();
}

Console.WriteLine("Producer arrêté.");
