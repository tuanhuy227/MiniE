using System.Text.Json;
using CartService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;

namespace CartService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CartController : ControllerBase
{
    private readonly IDistributedCache _cache;

    public CartController(IDistributedCache cache)
    {
        _cache = cache;
    }

    [HttpGet("{userId}")]
    public async Task<ActionResult<ShoppingCart>> GetCart(string userId)
    {
        var cartJson = await _cache.GetStringAsync(userId);
        if (string.IsNullOrEmpty(cartJson))
            return Ok(new ShoppingCart { UserId = userId });

        return JsonSerializer.Deserialize<ShoppingCart>(cartJson)!;
    }

    [HttpPost]
    public async Task<ActionResult<ShoppingCart>> UpdateCart(ShoppingCart cart)
    {
        var cartJson = JsonSerializer.Serialize(cart);
        await _cache.SetStringAsync(cart.UserId, cartJson);
        return Ok(cart);
    }

    [HttpDelete("{userId}")]
    public async Task<IActionResult> DeleteCart(string userId)
    {
        await _cache.RemoveAsync(userId);
        return Ok();
    }
}
