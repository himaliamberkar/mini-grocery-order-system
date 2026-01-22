using GroceryApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GroceryApi.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly GroceryDbContext _db;

    public ProductRepository(GroceryDbContext db)
    {
        _db = db;
    }

    public Task<List<Product>> GetAllAsync()
    {
        return _db.Products.AsNoTracking().OrderBy(p => p.Id).ToListAsync();
    }

    public Task<Product?> GetByIdAsync(int id)
    {
        return _db.Products.FirstOrDefaultAsync(p => p.Id == id);
    }

    public Task SaveChangesAsync()
    {
        return _db.SaveChangesAsync();
    }
}
