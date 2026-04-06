namespace OrderServiceSolution.Api.Services;

using AutoMapper;
using Microsoft.EntityFrameworkCore;
using OrderServiceSolution.Application.Models;
using OrderServiceSolution.Application.Persistance;
using OrderServiceSolution.Domain;

/// <summary>
/// Initializes a new instance of the <see cref="OrderService"/> class.
/// </summary>
public class OrderService() : IOrderService
{
    private readonly OrderAppDbContext _dbContext;
    private readonly IMapper _mapper;

    /// <summary>
    /// Initializes a new instance of the <see cref="OrderService"/> class.
    /// </summary>
    /// <param name="dbContext">.</param>
    /// <param name="mapper">mapper.</param>
    public OrderService(OrderAppDbContext dbContext, IMapper mapper)
        : this()
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }

    /// <inheritdoc/>
    public async Task<List<GetOrderResponse>> GetOrdersAsync()
    {
        var result = await _dbContext.Orders.ToListAsync();

        return _mapper.Map<List<GetOrderResponse>>(result);
    }

    /// <inheritdoc/>
    public async Task<GetOrderResponse> GetOrderByIdAsync(Guid id)
    {
        var order = await _dbContext.Orders
            .FirstOrDefaultAsync(x => x.Id == id);
        return _mapper.Map<GetOrderResponse>(order);
    }

    /// <inheritdoc/>
    public async Task<AddOrderRequestModel> CreateOrderWithProductsAsync(Order order)
    {
        if (order == null) throw new ArgumentNullException(nameof(order));

        var productNames = order.Products.Select(p => p.Name).ToList();

        if (productNames.Distinct().Count() != productNames.Count)
        {
            throw new Exception("В заказе присутствуют продукты с одинаковыми именами.");
        }

        var existingProductNames = await _dbContext.Products
            .Where(p => productNames.Contains(p.Name))
            .Select(p => p.Name)
            .ToListAsync();

        if (existingProductNames.Any())
        {
            var duplicates = string.Join(", ", existingProductNames);
            throw new Exception($"Продукты с именами ({duplicates}) уже существуют в базе.");
        }

        _dbContext.Orders.Add(order);
        await _dbContext.SaveChangesAsync();

        return _mapper.Map<AddOrderRequestModel>(order);
    }

    /// <inheritdoc/>
    public async Task<AddOrderRequestModel?> UpdateOrderAsync(Guid id)
    {
        var existingOrder = await _dbContext.Orders.FindAsync(id);
        if (existingOrder == null)
            return null;

        _dbContext.Orders.Update(existingOrder);
        await _dbContext.SaveChangesAsync();
        return _mapper.Map<AddOrderRequestModel>(existingOrder);
    }

    /// <inheritdoc/>
    public async Task<AddOrderRequestModel> DeleteOrderAsync(Guid id)
    {
        var existingOrder = await _dbContext.Orders.FindAsync(id);
        if (existingOrder == null)
            throw new KeyNotFoundException("Order not found");
        _dbContext.Orders.Remove(existingOrder);
        await _dbContext.SaveChangesAsync();
        return _mapper.Map<AddOrderRequestModel>(existingOrder);
    }
}
