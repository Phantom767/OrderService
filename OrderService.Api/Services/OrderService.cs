using Microsoft.EntityFrameworkCore;
using OrderService.Api.Data;
using OrderService.Api.Models;

namespace OrderService.Api.Services;

public class OrderService(AppDbContext dbContext) : IOrderService
{
    public async Task<List<Order>> GetOrders()
    {
        return await dbContext.Orders.ToListAsync();
    }
    public async Task<List<Order>> GetOrderByIdAsync(Guid id)
    {
        return await dbContext.Orders
            .Where(o => o.Id == id)
            .ToListAsync();
    }
    public async Task<Order> CreateOrders(Order order)
    {
        if (order == null)
            throw new ArgumentNullException(nameof(order));

        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync();
        return order;
    }
    public async Task<Order> UpdateOrder(Order order)
    {
        var existingOrder = await dbContext.Orders.FindAsync(order.Id);
        if (existingOrder == null)
            throw new KeyNotFoundException("Order not found");

        existingOrder.CustomerName = order.CustomerName;
        existingOrder.OrderDate = order.OrderDate;
        existingOrder.TotalAmount = order.TotalAmount;

        dbContext.Orders.Update(existingOrder);
        await dbContext.SaveChangesAsync();
        return existingOrder;
    }

    public async Task<Order> DeleteOrder(Order order)
    {
        var existingOrder = await dbContext.Orders.FindAsync(order.Id);
        if (existingOrder == null)
            throw new KeyNotFoundException("Order not found");
        dbContext.Orders.Remove(existingOrder);
        await dbContext.SaveChangesAsync();
        return existingOrder;
    }
    
}