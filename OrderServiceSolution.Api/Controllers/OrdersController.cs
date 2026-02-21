using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using OrderServiceSolution.Application.Models;
using OrderServiceSolution.Application.Services;
using OrderServiceSolution.Domain;

namespace OrderServiceSolution.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController(IOrderService orderService, IMapper mapper) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetOrders()
    {
        return Ok(mapper.Map<IEnumerable<GetOrderResponse>>(await orderService.GetOrdersAsync()));
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetOrderById(Guid id)
    {
        return Ok(mapper.Map<IEnumerable<GetOrderResponse>>(await orderService.GetOrderByIdAsync(id)));
    }
    [HttpPost]
    public async Task<IActionResult> CreateOrder(AddOrderRequestModel orderRequestModel)
    {
        var order = mapper.Map<Order>(orderRequestModel);
        await orderService.CreateOrdersAsync(order);
        var response = mapper.Map<GetOrderResponse>(order);
        
        return Ok(mapper.Map<IEnumerable<GetOrderResponse>>(
            CreatedAtAction(nameof(GetOrders), new { id = response.Id }, response)));
    }
    [HttpPut]
    public async Task<IActionResult> UpdateOrder(Order orders)
    {
        return Ok(mapper.Map<IActionResult>(await orderService.UpdateOrderAsync(orders)));
    }
    [HttpDelete]
    public async Task<IActionResult> DeleteOrder(Order orders)
    {
        return Ok(mapper.Map<IActionResult>(await orderService.DeleteOrderAsync(orders)));
    }
}