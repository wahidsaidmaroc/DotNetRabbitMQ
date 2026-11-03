using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

const string queueName = "demo1_hello";

Console.OutputEncoding = Encoding.UTF8;

var factory = new ConnectionFactory { HostName = "localhost" };
await using var connection = await factory.CreateConnectionAsync();
await using var channel = await connection.CreateChannelAsync();

await channel.QueueDeclareAsync(
    queue: queueName,
    durable: false,
    exclusive: false,
    autoDelete: false);

await channel.BasicQosAsync(prefetchSize: 0, prefetchCount: 1, global: false);

var consumer = new AsyncEventingBasicConsumer(channel);
consumer.ReceivedAsync += async (_, eventArgs) =>
{
    var message = Encoding.UTF8.GetString(eventArgs.Body.Span);
    Console.WriteLine($"[Recu] {message}");
    await channel.BasicAckAsync(deliveryTag: eventArgs.DeliveryTag, multiple: false);
};

var consumerTag = await channel.BasicConsumeAsync(
    queue: queueName,
    autoAck: false,
    consumer: consumer);

Console.WriteLine("En attente de messages... Appuyez sur Entree pour quitter.");
Console.ReadLine();

await channel.BasicCancelAsync(consumerTag);
