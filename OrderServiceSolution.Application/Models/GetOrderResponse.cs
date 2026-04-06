using OrderServiceSolution.Contracts.Enums;
using OrderServiceSolution.Domain;

namespace OrderServiceSolution.Application.Models;

public class GetOrderResponse
{
    public Guid Id { get; init; }
    public Customer? Customer { get; init; }
    public decimal TotalAmount { get; init; }
    public OrderStatus Status { get; init; }
    public List<Product> Products { get; init; } = [];
}