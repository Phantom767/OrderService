using Contracts;
using DeliveryService.Api.Models;
using DeliveryService.Api.Persistance;
using MassTransit;

namespace DeliveryService.Api;

public class OrderCreatedConsumer : IConsumer<IOrderCreated>
{
    private readonly DeliveryDbContext _dbContext;

    public OrderCreatedConsumer(DeliveryDbContext dbContext) => _dbContext = dbContext;

    public async Task Consume(ConsumeContext<IOrderCreated> context)
    {
        var message = context.Message;
        
        // Логика: создаем запись в базе доставок
        var delivery = new Delivery 
        { 
            OrderId = message.OrderId, 
            Status = "Pending" 
        };
        
        _dbContext.Deliveries.Add(delivery);
        await _dbContext.SaveChangesAsync();
    }
}