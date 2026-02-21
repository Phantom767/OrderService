using ProductService.Api.ModelProduct;

namespace ProductService.Api.Services;

public interface IProductsService
{
    public Task<List<Product>> GetProductsAsync();
    public Task<List<Product>> GetProductByIdAsync(Guid id);
    public Task<Product> CreateProductsAsync(Product order);
    public Task<Product> UpdateProductAsync(Product order);
    public Task<Product> DeleteProductAsync(Product order);
}