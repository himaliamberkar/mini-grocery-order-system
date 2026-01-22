using Microsoft.EntityFrameworkCore;

namespace GroceryApi.Models;

public static class DatabaseSeeder
{
    public static async Task SeedProductsAsync(GroceryDbContext db)
    {
        if (await db.Products.AnyAsync())
        {
            return;
        }

        db.Products.AddRange(
            new Product { Name = "Milk", Price = 50, Stock = 20 },
            new Product { Name = "Bread", Price = 30, Stock = 25 },
            new Product { Name = "Eggs (6)", Price = 60, Stock = 15 },
            new Product { Name = "Rice (1kg)", Price = 70, Stock = 10 }
        );

        await db.SaveChangesAsync();
    }
}
