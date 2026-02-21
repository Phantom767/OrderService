using OrderServiceSolution.Contracts.Enums;
using OrderServiceSolution.Domain.Interfaces;

namespace OrderServiceSolution.Domain;

public class Order : Dictionary, ITimeAuditable
{
    public new Guid Id { get; init; }
    public string? CustomerName { get; set; }
    public decimal TotalAmount { get; set; }
    public OrderStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}