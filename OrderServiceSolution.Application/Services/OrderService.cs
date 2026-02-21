using Microsoft.EntityFrameworkCore;
using OrderServiceSolution.Application.Persistance;
using OrderServiceSolution.Domain;

namespace OrderServiceSolution.Application.Services;

public class OrderService(AppDbContext dbContext) : IOrderService
{
    public async Task<List<Order>> GetOrdersAsync()
    {
        return await dbContext.Orders.ToListAsync();
    }
    public async Task<List<Order>> GetOrderByIdAsync(Guid id)
    {
        return await dbContext.Orders
            .Where(o => o.Id == id)
            .ToListAsync();
    }
    public async Task<Order> CreateOrdersAsync(Order order)
    {
        if (order == null)
            throw new ArgumentNullException(nameof(order));

        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync();
        return order;
    }
    public async Task<Order> UpdateOrderAsync(Order order)
    {
        var existingOrder = await dbContext.Orders.FindAsync(order.Id);
        if (existingOrder == null)
            throw new KeyNotFoundException("Order not found");

        existingOrder.CustomerName = order.CustomerName;
        existingOrder.CreatedAt = order.UpdatedAt;
        existingOrder.TotalAmount = order.TotalAmount;
        existingOrder.Status = order.Status;

        dbContext.Orders.Update(existingOrder);
        await dbContext.SaveChangesAsync();
        return existingOrder;
    }

    public async Task<Order> DeleteOrderAsync(Order order)
    {
        var existingOrder = await dbContext.Orders.FindAsync(order.Id);
        if (existingOrder == null)
            throw new KeyNotFoundException("Order not found");
        dbContext.Orders.Remove(existingOrder);
        await dbContext.SaveChangesAsync();
        return existingOrder;
    }
    
}