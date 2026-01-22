using GroceryApi.Models;
using GroceryApi.Repositories;
using Microsoft.EntityFrameworkCore;

namespace GroceryApi.Services;

public class OrderService : IOrderService
{
    private readonly GroceryDbContext _db;
    private readonly IProductRepository _productRepository;
    private readonly IOrderRepository _orderRepository;

    public OrderService(
        GroceryDbContext db,
        IProductRepository productRepository,
        IOrderRepository orderRepository)
    {
        _db = db;
        _productRepository = productRepository;
        _orderRepository = orderRepository;
    }

    public async Task<OrderServiceResult<CreateOrderResponse>> PlaceOrderAsync(CreateOrderRequest request)
    {
        if (request.Quantity <= 0)
        {
            return OrderServiceResult<CreateOrderResponse>.Fail("Quantity must be greater than 0.");
        }

        await using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            var product = await _productRepository.GetByIdAsync(request.ProductId);
            if (product is null)
            {
                return OrderServiceResult<CreateOrderResponse>.Fail("Product not found.");
            }

            if (product.Stock < request.Quantity)
            {
                return OrderServiceResult<CreateOrderResponse>.Fail("Insufficient stock.");
            }

            product.Stock -= request.Quantity;

            var order = new Order
            {
                ProductId = product.Id,
                Quantity = request.Quantity,
                TotalPrice = product.Price * request.Quantity,
                CreatedAt = DateTime.UtcNow
            };

            await _orderRepository.AddAsync(order);
            await _db.SaveChangesAsync();

            await transaction.CommitAsync();

            return OrderServiceResult<CreateOrderResponse>.Ok(new CreateOrderResponse
            {
                OrderId = order.Id,
                TotalPrice = order.TotalPrice,
                CreatedAt = order.CreatedAt
            });
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}
