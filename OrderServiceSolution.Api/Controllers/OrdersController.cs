namespace OrderServiceSolution.Api.Controllers;

using AutoMapper;
using MassTransit;
using Microsoft.AspNetCore.Mvc;
using OrderServiceSolution.Api.Services;
using OrderServiceSolution.Application.Models;
using OrderServiceSolution.Domain;

/// <summary>
/// OrdersController.
/// </summary>
/// <returns>Mapped destination object.</returns>
[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IMapper _mapper;
    private readonly IOrderService _orderService;
    private readonly IPublishEndpoint _publishEndpoint;

    /// <summary>
    /// Initializes a new instance of the <see cref="OrdersController"/> class.
    /// </summary>
    /// <param name="mapper">.</param>
    /// <param name="orderService">a.</param>
    /// <param name="publishEndpoint">d.</param>
    public OrdersController(
        IMapper mapper,
        IOrderService orderService,
        IPublishEndpoint publishEndpoint)
    {
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
        _publishEndpoint = publishEndpoint ?? throw new ArgumentNullException(nameof(publishEndpoint));
    }

    /// <summary>
    /// GetOrders.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [HttpGet]
    public async Task<IActionResult> GetOrders()
    {
        var response = await _orderService.GetOrdersAsync();

        return Ok(response);
    }

    /// <summary>
    /// GetOrderById.
    /// </summary>
    /// <param name="id"> ById. </param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetOrderById(Guid id)
    {
        var result = await _orderService.GetOrderByIdAsync(id);

        return Ok(result);
    }

    /// <summary>
    /// CreateOrder.
    /// </summary>
    /// <param name="orderRequestModel"> Create. </param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation. </returns>
    [HttpPost]
    public async Task<IActionResult> CreateOrder(AddOrderRequestModel orderRequestModel)
    {
        var order = _mapper.Map<Order>(orderRequestModel);
        var createdOrder = await _orderService.CreateOrderWithProductsAsync(order);
        var response = _mapper.Map<GetOrderResponse>(createdOrder);
        return Ok(response);
    }

    /// <summary>
    /// UpdateOrder.
    /// </summary>
    /// <param name="id"> representing the asynchronous operation. </param>
    /// <returns>A <see cref="Task{TResult}"/> representing the result of the asynchronous operation.</returns>
    [HttpPut]
    public async Task<IActionResult> UpdateOrder(Guid id)
    {
        var result = await _orderService.UpdateOrderAsync(id);
        return Ok(result);
    }

    /// <summary>
    /// DeleteOrder.
    /// </summary>
    /// <param name="id"> Delete. </param>
    /// <returns>A <see cref="Task{TResult}"/> representing the result of the asynchronous operation.</returns>
    [HttpDelete]
    public async Task<IActionResult> DeleteOrder(Guid id)
    {
        var result = await _orderService.DeleteOrderAsync(id);
        return Ok(result);
    }
}