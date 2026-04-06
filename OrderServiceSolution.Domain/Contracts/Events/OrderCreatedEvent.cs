namespace OrderServiceSolution.Domain.Contracts.Events;

public class OrderCreatedEvent
{
    public Customer? Customer { get; init; }
    public decimal TotalAmount { get; init; }
}