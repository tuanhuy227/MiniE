using MassTransit;
using MediatR;
using MiniCommerce.Contracts.Events;
using MiniCommerce.Contracts.Protos;
using OrderService.Data;
using OrderService.Models;

namespace OrderService.Features.Orders.Commands;

public record CreateOrderItemDto(Guid ProductId, int Quantity);
public record CreateOrderCommand(string UserId, List<CreateOrderItemDto> Items) : IRequest<Guid>;

public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, Guid>
{
    private readonly OrderDbContext _context;
    private readonly MiniCommerce.Contracts.Protos.AuthService.AuthServiceClient _authClient;
    private readonly MiniCommerce.Contracts.Protos.ProductService.ProductServiceClient _productClient;
    private readonly IPublishEndpoint _publishEndpoint;

    public CreateOrderHandler(
        OrderDbContext context,
        MiniCommerce.Contracts.Protos.AuthService.AuthServiceClient authClient,
        MiniCommerce.Contracts.Protos.ProductService.ProductServiceClient productClient,
        IPublishEndpoint publishEndpoint)
    {
        _context = context;
        _authClient = authClient;
        _productClient = productClient;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        // 1. Check user
        var userResponse = await _authClient.CheckUserAsync(new CheckUserRequest { UserId = request.UserId });
        if (!userResponse.Exists)
            throw new Exception("User not found");

        var order = new Order
        {
            Id = Guid.NewGuid(),
            UserId = request.UserId,
            CreatedAt = DateTime.UtcNow,
            TotalAmount = 0
        };

        foreach (var item in request.Items)
        {
            // 2. Check stock
            var stockResponse = await _productClient.CheckStockAsync(new CheckStockRequest 
            { 
                ProductId = item.ProductId.ToString(), 
                Quantity = item.Quantity 
            });

            if (!stockResponse.Available)
                throw new Exception($"Product {item.ProductId} out of stock");

            var orderItem = new OrderItem
            {
                Id = Guid.NewGuid(),
                ProductId = item.ProductId,
                ProductName = "Product " + item.ProductId, // In real app, get from product service
                Price = (decimal)stockResponse.Price,
                Quantity = item.Quantity,
                OrderId = order.Id
            };

            order.Items.Add(orderItem);
            order.TotalAmount += orderItem.Price * orderItem.Quantity;
        }

        // 3. Save order
        _context.Orders.Add(order);
        await _context.SaveChangesAsync(cancellationToken);

        // 4. Publish event
        await _publishEndpoint.Publish(new OrderCreatedEvent
        {
            OrderId = order.Id,
            UserId = order.UserId,
            Email = userResponse.Email,
            TotalAmount = order.TotalAmount,
            CreatedAt = order.CreatedAt
        }, cancellationToken);

        return order.Id;
    }
}
