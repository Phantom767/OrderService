namespace DeliveryService.Api.Models;

public class Delivery
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public string Address { get; set; }
    public string Status { get; set; }
}