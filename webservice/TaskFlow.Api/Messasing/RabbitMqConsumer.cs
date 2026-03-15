using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using TaskFlow.Api.Data;
using TaskFlow.Api.Models;
using TaskFlow.Api.WebSockets;

namespace TaskFlow.Api.Messaging;

public class RabbitMqConsumer : BackgroundService
{
    private readonly IConfiguration _configuration;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly string _queueName;
    private readonly NotificationWebSocketHandler _webSocketHandler;
    private IConnection? _connection;
    private IChannel? _channel;

    // --- Constructor
    public RabbitMqConsumer(
        IConfiguration configuration,
        IServiceScopeFactory scopeFactory,
        NotificationWebSocketHandler webSocketHandler
    )
    {
        _configuration = configuration;
        _scopeFactory = scopeFactory;
        _webSocketHandler = webSocketHandler;

        var rabbitSettings = _configuration.GetSection("RabbitMQ");
        _queueName = rabbitSettings["QueueName"]!;
    }

    // ---
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var rabbitSettings = _configuration.GetSection("RabbitMQ");

        var factory = new ConnectionFactory
        {
            HostName = rabbitSettings["Host"]!,
            Port = int.Parse(rabbitSettings["Port"]!),
            UserName = rabbitSettings["Username"]!,
            Password = rabbitSettings["Password"]!
        };

        _connection = await factory.CreateConnectionAsync(stoppingToken);
        _channel = await _connection.CreateChannelAsync(cancellationToken: stoppingToken);

        await _channel.QueueDeclareAsync(
            queue: _queueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            cancellationToken: stoppingToken
        );

        var consumer = new AsyncEventingBasicConsumer(_channel);

        consumer.ReceivedAsync += async (model, ea) =>
        {
            var body = ea.Body.ToArray();
            var json = Encoding.UTF8.GetString(body);

            Console.WriteLine($"[RABBITMQ] - Mensagem recebida: {json}");

            var message = JsonSerializer.Deserialize<TaskNotificationMessage>(json)!;

            if (message is not null) await SaveNotificationAsync(message);

            // Confirma que a mensagem foi processada
            await _channel.BasicAckAsync(ea.DeliveryTag, false);
        };
    
        await _channel.BasicConsumeAsync(
            queue: _queueName,
            autoAck: false,
            consumer: consumer,
            cancellationToken: stoppingToken
        );

        // Mantém o consumer rodando
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    // ---
    private async Task SaveNotificationAsync(TaskNotificationMessage message)
    {
        using var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var notification = new Notification
        {
            Message = $"Nova tarefa criada: {message.TaskTitle}",
            UserId = message.UserId
        };

        context.Notifications.Add(notification);
        await context.SaveChangesAsync();

        Console.WriteLine($"[RABBITMQ] - Notificação salva: {notification.Message}");

        // Socket
        await _webSocketHandler.SendToUserAsync(message.UserId, new
        {
            type = "notification",
            message = notification.Message,
            createdAt = notification.CreatedAt
        });
    }
}