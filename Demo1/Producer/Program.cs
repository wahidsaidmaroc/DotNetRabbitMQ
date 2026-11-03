using System.Text;
using RabbitMQ.Client;

const string queueName = "demo1_hello";

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

var factory = new ConnectionFactory { HostName = "localhost" };
await using var connection = await factory.CreateConnectionAsync();
await using var channel = await connection.CreateChannelAsync();

await channel.QueueDeclareAsync(
    queue: queueName,
    durable: false,
    exclusive: false,
    autoDelete: false);

Console.WriteLine("Ecrivez un message ('exit' pour quitter).");

while (true)
{
    Console.Write("> ");
    var message = Console.ReadLine();

    if (message is null || message.Equals("exit", StringComparison.OrdinalIgnoreCase))
        break;

    if (string.IsNullOrWhiteSpace(message))
        continue;

    var body = Encoding.UTF8.GetBytes(message);
    await channel.BasicPublishAsync(
        exchange: string.Empty,
        routingKey: queueName,
        body: body);

    Console.WriteLine($"[Envoye] {message}");
}
