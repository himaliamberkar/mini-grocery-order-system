using GroceryApi.Models;

namespace GroceryApi.Repositories;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task SaveChangesAsync();
}
