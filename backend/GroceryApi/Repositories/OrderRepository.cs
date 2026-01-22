using GroceryApi.Models;

namespace GroceryApi.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly GroceryDbContext _db;

    public OrderRepository(GroceryDbContext db)
    {
        _db = db;
    }

    public Task AddAsync(Order order)
    {
        _db.Orders.Add(order);
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync()
    {
        return _db.SaveChangesAsync();
    }
}
