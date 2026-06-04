using MassTransit;
using MiniCommerce.Contracts.Events;

namespace NotificationService.Consumers;

public class OrderCreatedConsumer : IConsumer<OrderCreatedEvent>
{
    private readonly ILogger<OrderCreatedConsumer> _logger;

    public OrderCreatedConsumer(ILogger<OrderCreatedConsumer> logger)
    {
        _logger = logger;
    }

    public Task Consume(ConsumeContext<OrderCreatedEvent> context)
    {
        var message = context.Message;
        _logger.LogInformation("Notification: Order {OrderId} created for user {UserId} ({Email}). Total: {TotalAmount}",
            message.OrderId, message.UserId, message.Email, message.TotalAmount);
        
        // In real app, send email here
        
        return Task.CompletedTask;
    }
}
