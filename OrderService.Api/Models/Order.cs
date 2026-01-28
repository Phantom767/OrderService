namespace OrderService.Api.Models;

public class Order
{
    public Guid Id { get; set; }
    public string? CustomerName { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
}