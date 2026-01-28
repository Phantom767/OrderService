using OrderService.Api.Models;

namespace OrderService.Api.Services;

public interface IOrderService
{
    public Task<List<Order>> GetOrders();
}