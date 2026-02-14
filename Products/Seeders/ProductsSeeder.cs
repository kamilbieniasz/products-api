using Microsoft.EntityFrameworkCore;
using Products.Entities;

namespace Products.Seeders;

public class ProductsSeeder
{
    private readonly ProductsDbContext _dbContext;

    public ProductsSeeder(ProductsDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    public void Seed()
    {
        if (_dbContext.Database.CanConnect())
        {
            var pendingMigrations = _dbContext.Database.GetPendingMigrations();
            if (pendingMigrations != null && pendingMigrations.Any())
            {
                _dbContext.Database.Migrate();
            }

            if (!_dbContext.Roles.Any())
            {
                var roles = GetRoles();
                _dbContext.Roles.AddRange(roles);
                _dbContext.SaveChanges();
            }

            if (!_dbContext.Products.Any())
            {
                var products = GetProducts();
                _dbContext.Products.AddRange(products);
                _dbContext.SaveChanges();
            }
        }
    }

    private IEnumerable<Product> GetProducts()
    {
        var products = new List<Product>()
        {
            new Product()
            {
                Name = "Product 1",
                Description = "Product 1 description",
                Price = 100.00M
            },
            new Product()
            {
                Name = "Product 2",
                Description = "Product 2 description",
                Price = 200.00M
            },
            new Product()
            {
                Name = "Product 3",
                Description = "Product 3 description",
                Price = 300.00M
            }
        };

        return products;
    }
    
    private IEnumerable<Role> GetRoles()
    {
        var roles = new List<Role>()
        {
            new Role()
            {
                Name = "User"
            },
            new Role()
            {
                Name = "Admin"
            }
        };

        return roles;
    }
}