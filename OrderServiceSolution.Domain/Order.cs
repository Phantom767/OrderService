using OrderServiceSolution.Contracts.Enums;
using OrderServiceSolution.Domain.Interfaces;

namespace OrderServiceSolution.Domain;

public class Order : Dictionary, ITimeAuditable
{
    public decimal TotalAmount { get; set; }
    public OrderStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public Customer? Customer { get; init; }
    public Guid CustomerId { get; init; }
    public List<Product> Products { get; init; } = [];
}