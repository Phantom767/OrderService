namespace Contracts;

public interface IOrderCreated
{
    Guid OrderId { get; }
    string CustomerName { get; }
}