using Microsoft.EntityFrameworkCore;
using ProductService.Api.Persistance;
using ProductService.Api.ModelProduct;

namespace ProductService.Api.Services;

public class ProductsService(ProductsDb dbContext) : IProductsService
{
    public async Task<List<Product>> GetProductsAsync()
    {
        return await dbContext.Orders.ToListAsync();
    }
    public async Task<List<Product>> GetProductByIdAsync(Guid id)
    {
        return await dbContext.Orders
            .Where(o => o.Id == id)
            .ToListAsync();
    }
    public async Task<Product> CreateProductsAsync(Product order)
    {
        if (order == null)
            throw new ArgumentNullException(nameof(order));

        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync();
        return order;
    }
    public async Task<Product> UpdateProductAsync(Product order)
    {
        var existingOrder = await dbContext.Orders.FindAsync(order.Id);
        if (existingOrder == null)
            throw new KeyNotFoundException("Order not found");

        existingOrder.Name = order.Name;
        existingOrder.Price = order.Price;
        existingOrder.StockQuantity = order.StockQuantity;

        dbContext.Orders.Update(existingOrder);
        await dbContext.SaveChangesAsync();
        return existingOrder;
    }

    public async Task<Product> DeleteProductAsync(Product order)
    {
        var existingOrder = await dbContext.Orders.FindAsync(order.Id);
        if (existingOrder == null)
            throw new KeyNotFoundException("Order not found");
        dbContext.Orders.Remove(existingOrder);
        await dbContext.SaveChangesAsync();
        return existingOrder;
    }
    
}