// ============================================================
// src/Common/Messaging/RabbitMQEventBus.cs
// ============================================================
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

namespace RestaurantOrderSystem.Common.Messaging;

public class RabbitMQEventBus : IEventBus, IDisposable
{
    private readonly IConnection _connection;
    private readonly IModel _channel;
    private readonly string _exchangeName = "restaurant.events";

    public RabbitMQEventBus(string hostname = "localhost")
    {
        var factory = new ConnectionFactory
        {
            HostName = hostname,
            DispatchConsumersAsync = true,
            AutomaticRecoveryEnabled = true
        };

        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();

        _channel.ExchangeDeclare(
            exchange: _exchangeName,
            type: ExchangeType.Topic,
            durable: true,
            autoDelete: false
        );
    }

    public async Task PublishAsync<T>(T @event) where T : class
    {
        var routingKey = typeof(T).Name;
        var message = JsonSerializer.Serialize(@event);
        var body = Encoding.UTF8.GetBytes(message);

        var properties = _channel.CreateBasicProperties();
        properties.Persistent = true;
        properties.ContentType = "application/json";
        properties.MessageId = Guid.NewGuid().ToString();

        _channel.BasicPublish(
            exchange: _exchangeName,
            routingKey: routingKey,
            basicProperties: properties,
            body: body
        );

        Console.WriteLine($"[EventBus] Published: {routingKey}");
        await Task.CompletedTask;
    }

    public void Subscribe<T>(Func<T, Task> handler) where T : class
    {
        var eventName = typeof(T).Name;
        var queueName = $"{eventName}.queue";

        _channel.QueueDeclare(
            queue: queueName,
            durable: true,
            exclusive: false,
            autoDelete: false
        );

        _channel.QueueBind(
            queue: queueName,
            exchange: _exchangeName,
            routingKey: eventName
        );

        _channel.BasicQos(prefetchSize: 0, prefetchCount: 1, global: false);

        var consumer = new AsyncEventingBasicConsumer(_channel);

        consumer.Received += async (sender, ea) =>
        {
            try
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);
                var @event = JsonSerializer.Deserialize<T>(message);

                if (@event != null)
                {
                    Console.WriteLine($"[EventBus] Received: {eventName}");
                    await handler(@event);
                }

                _channel.BasicAck(deliveryTag: ea.DeliveryTag, multiple: false);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[EventBus] Error: {ex.Message}");
                _channel.BasicNack(ea.DeliveryTag, false, true);
            }
        };

        _channel.BasicConsume(
            queue: queueName,
            autoAck: false,
            consumer: consumer
        );

        Console.WriteLine($"[EventBus] Subscribed to: {eventName}");
    }

    public void Dispose()
    {
        _channel?.Close();
        _connection?.Close();
    }
}