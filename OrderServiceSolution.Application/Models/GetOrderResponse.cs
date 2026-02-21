namespace OrderServiceSolution.Application.Models;

public class GetOrderResponse
{
    public Guid Id { get; set; }
    public string? CustomerName { get; set; }
    public decimal TotalAmount { get; set; }
}