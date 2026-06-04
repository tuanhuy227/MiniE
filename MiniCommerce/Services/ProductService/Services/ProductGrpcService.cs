using Grpc.Core;
using Microsoft.EntityFrameworkCore;
using MiniCommerce.Contracts.Protos;
using ProductService.Data;

namespace ProductService.Services;

public class ProductGrpcService : MiniCommerce.Contracts.Protos.ProductService.ProductServiceBase
{
    private readonly ProductDbContext _context;

    public ProductGrpcService(ProductDbContext context)
    {
        _context = context;
    }

    public override async Task<CheckStockResponse> CheckStock(CheckStockRequest request, ServerCallContext context)
    {
        var product = await _context.Products.FindAsync(Guid.Parse(request.ProductId));
        if (product == null)
        {
            return new CheckStockResponse { Available = false };
        }

        return new CheckStockResponse
        {
            Available = product.Stock >= request.Quantity,
            Price = (double)product.Price
        };
    }
}
