namespace OrderServiceSolution.Application.Models;

public class AddOrderRequestModel
{
    public string? CustomerName { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
}