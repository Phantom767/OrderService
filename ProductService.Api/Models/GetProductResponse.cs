namespace ProductService.Api.Models;

public class GetProductResponse
{
    public Guid Id { get; init; }
    public string? CustomerName { get; init; }
    public decimal Price { get; init; }
    public int StockQuantity { get; init; }
}