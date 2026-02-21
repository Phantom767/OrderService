using Microsoft.EntityFrameworkCore;
using ProductService.Api.ModelProduct;

namespace ProductService.Api.Persistance;

public class ProductsDb(DbContextOptions<ProductsDb> options) : DbContext(options)
{
    public DbSet<Product> Orders => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ProductsDb).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}