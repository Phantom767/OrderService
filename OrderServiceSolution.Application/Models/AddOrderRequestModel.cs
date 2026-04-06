using OrderServiceSolution.Contracts.Enums;
using OrderServiceSolution.Domain;

namespace OrderServiceSolution.Application.Models;

public class AddOrderRequestModel
{
    public Customer? Customer { get; init; }
    public decimal TotalAmount { get; set; }
    public OrderStatus Status { get; set; }
    public List<Product> Products { get; init; } = [];
    
}