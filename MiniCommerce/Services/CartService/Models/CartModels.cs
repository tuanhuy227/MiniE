namespace CartService.Models;

public class CartItem
{
    public string ProductId { get; set; } = default!;
    public string ProductName { get; set; } = default!;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
}

public class ShoppingCart
{
    public string UserId { get; set; } = default!;
    public List<CartItem> Items { get; set; } = new();
}
