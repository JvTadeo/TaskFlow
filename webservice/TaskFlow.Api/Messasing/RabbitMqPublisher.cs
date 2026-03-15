using System.Text;
using System.Text.Json;
using RabbitMQ.Client;

namespace TaskFlow.Api.Messaging;
public class RabbitMqPublisher : IDisposable
{
    private readonly IConnection _connection;
    private readonly IChannel _channel;
    private  readonly string _queueName;

    // --- Construtor
    public RabbitMqPublisher(IConfiguration configuration)
    {
        var rabbitSettings = configuration.GetSection("RabbitMQ");
        _queueName = rabbitSettings["QueueName"]!;

        var factory = new ConnectionFactory
        {
            HostName = rabbitSettings["Host"]!,
            Port = int.Parse(rabbitSettings["Port"]!),
            UserName = rabbitSettings["Username"]!,
            Password = rabbitSettings["Password"]!
        };

        _connection = factory.CreateConnectionAsync().GetAwaiter().GetResult();
        _channel = _connection.CreateChannelAsync().GetAwaiter().GetResult();

        // Declara a fila (cria se não existir)
        _channel.QueueDeclareAsync(
            queue: _queueName,
            durable: true,
            exclusive: false,
            autoDelete: false
        ).GetAwaiter().GetResult();
    }

    // --- Publisher
    public async Task PublishAsyn<T>(T message)
    {
        var json = JsonSerializer.Serialize(message);
        var body = Encoding.UTF8.GetBytes(json);

        var properties = new BasicProperties
        {
            Persistent = true
        };

        await _channel.BasicPublishAsync(
            exchange: string.Empty,
            routingKey: _queueName,
            mandatory: false,
            basicProperties: properties,
            body: body
        );

        Console.WriteLine($"[RABBITMQ] - Mensagem publicada: {json}");
    }

    public void Dispose()
    {
        _channel?.CloseAsync();
        _connection?.CloseAsync();
    }
}