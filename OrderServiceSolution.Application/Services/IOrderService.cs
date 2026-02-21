using OrderServiceSolution.Domain;

namespace OrderServiceSolution.Application.Services;

public interface IOrderService
{
    public Task<List<Order>> GetOrdersAsync();
    public Task<List<Order>> GetOrderByIdAsync(Guid id);
    public Task<Order> CreateOrdersAsync(Order order);
    public Task<Order> UpdateOrderAsync(Order order);
    public Task<Order> DeleteOrderAsync(Order order);
}