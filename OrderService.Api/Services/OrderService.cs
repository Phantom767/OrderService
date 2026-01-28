using Microsoft.EntityFrameworkCore;
using OrderService.Api.Data;
using OrderService.Api.Models;

namespace OrderService.Api.Services;

public class OrderService(AppDbContext dbContext) : IOrderService
{
    public async Task<List<Order>> GetOrders()
    {
        var result = await dbContext.Orders.ToListAsync();

        return result;
    }
}