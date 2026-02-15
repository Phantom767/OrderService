using OrderService.Api.Models;

namespace OrderService.Api.Services;

public interface IOrderService
{
    public Task<List<Order>> GetOrders();
    public Task<List<Order>> GetOrderByIdAsync(Guid id);
    public Task<Order> CreateOrders(Order order);
    public Task<Order> UpdateOrder(Order order);
    public Task<Order> DeleteOrder(Order order);
}