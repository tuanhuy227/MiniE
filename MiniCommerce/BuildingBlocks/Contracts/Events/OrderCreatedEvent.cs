namespace MiniCommerce.Contracts.Events;

public record OrderCreatedEvent
{
    public Guid OrderId { get; init; }
    public string UserId { get; init; } = default!;
    public string Email { get; init; } = default!;
    public decimal TotalAmount { get; init; }
    public DateTime CreatedAt { get; init; }
}
