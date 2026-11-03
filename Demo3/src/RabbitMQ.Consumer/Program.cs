using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using RabbitMQ.Shared.Configuration;
using RabbitMQ.Shared.Connection;
using RabbitMQ.Shared.Models;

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

// Prefetch = 1 : le consumer traite un message à la fois
await channel.BasicQosAsync(prefetchSize: 0, prefetchCount: 1, global: false);

Console.ForegroundColor = ConsoleColor.Magenta;
Console.WriteLine("╔══════════════════════════════════════════════╗");
Console.WriteLine("║       RabbitMQ Consumer — .NET 10            ║");
Console.WriteLine("║  En attente de messages…                     ║");
Console.WriteLine("║  Ctrl+C pour quitter                         ║");
Console.WriteLine("╚══════════════════════════════════════════════╝");
Console.ResetColor();

Console.WriteLine($"Connecté à RabbitMQ {settings.HostName}:{settings.Port}");
Console.WriteLine($"Queue: {settings.QueueName}");
Console.WriteLine();

// ── Consumer ───────────────────────────────────────────────
var consumer = new AsyncEventingBasicConsumer(channel);

consumer.ReceivedAsync += async (_, ea) =>
{
    try
    {
        var body = ea.Body.ToArray();
        var json = Encoding.UTF8.GetString(body);
        var message = JsonSerializer.Deserialize<MessageEnvelope>(json);

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"  ✔ Message reçu [{message?.Id}]");
        Console.ResetColor();
        Console.WriteLine($"    De       : {message?.Sender}");
        Console.WriteLine($"    Contenu  : {message?.Content}");
        Console.WriteLine($"    Horodatage: {message?.Timestamp:yyyy-MM-dd HH:mm:ss.fff}");
        Console.WriteLine();

        // Acknowledge
        await channel.BasicAckAsync(ea.DeliveryTag, multiple: false);
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"  ✘ Erreur de traitement : {ex.Message}");
        Console.ResetColor();

        // Reject and requeue
        await channel.BasicNackAsync(ea.DeliveryTag, multiple: false, requeue: true);
    }
};

await channel.BasicConsumeAsync(
    queue: settings.QueueName,
    autoAck: false,
    consumer: consumer);

// ── Garder le processus en vie ─────────────────────────────
using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    cts.Cancel();
};

try
{
    await Task.Delay(Timeout.Infinite, cts.Token);
}
catch (OperationCanceledException)
{
    // Arrêt normal
}

Console.WriteLine("Consumer arrêté.");
