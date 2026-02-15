using Microsoft.AspNetCore.Mvc;
using OrderService.Api.Services;
using OrderService.Api.Data;
using OrderService.Api.Models;

namespace OrderService.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController(IOrderService orderService, AppDbContext context) : ControllerBase
{
    private readonly AppDbContext _context = context;
    [HttpGet]
    public async Task<IActionResult> GetListAsync()
    {
        var result = await orderService.GetOrders();
        return Ok(result);
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetOrder(Guid id)
    {
        return await orderService.GetOrderByIdAsync(id) is { } order 
            ? Ok(order) 
            : NotFound();
    }
    [HttpPost]
    public async Task<IActionResult> CreateOrderAsync([FromBody] Order orderDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var createdOrder = await orderService.CreateOrders(orderDto);
        
        return CreatedAtAction(nameof(GetOrder), new { id = createdOrder.Id }, createdOrder);
    }
    [HttpPut]
    public async Task<IActionResult> UpdateOrderAsync(Order orders)
    {
        return await orderService.UpdateOrder(orders) is { } order
            ? Ok(order)
            : NotFound();
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteOrderAsync(Order orders)
    {
        return await orderService.DeleteOrder(orders) is { } order
            ? Ok(order)
            : NotFound();
    }
}