namespace OrderServiceSolution.Api.Services;

using OrderServiceSolution.Application.Models;
using OrderServiceSolution.Domain;

public interface IOrderService
{
    /// <summary>
    /// GetOrdersAsync.
    /// </summary>
    /// <returns>A <see cref="Task{TResult}"/> representing the result of the asynchronous operation.</returns>
    public Task<List<GetOrderResponse>> GetOrdersAsync();

    /// <summary>
    /// GetOrderByIdAsync.
    /// </summary>
    /// <param name="id"> .</param>
    /// <returns>A <see cref="Task{TResult}"/> representing the result of the asynchronous operation.</returns>
    public Task<GetOrderResponse> GetOrderByIdAsync(Guid id);

    /// <summary>
    /// CreateOrdersAsync.
    /// </summary>
    /// <param name="order"> .</param>
    /// <returns>A <see cref="Task{TResult}"/> representing the result of the asynchronous operation.</returns>
    public Task<AddOrderRequestModel> CreateOrderWithProductsAsync(Order order);

    /// <summary>
    /// UpdateOrderAsync.
    /// </summary>
    /// <param name="order">.</param>
    /// <param name="id"></param>
    /// <returns>A <see cref="Task{TResult}"/> representing the result of the asynchronous operation.</returns>
    public Task<AddOrderRequestModel?> UpdateOrderAsync(Guid id);

    /// <summary>
    /// DeleteOrderAsync.
    /// </summary>
    /// <param name="order">.</param>
    /// <param name="id"></param>
    /// <returns>A <see cref="Task{TResult}"/> representing the result of the asynchronous operation.</returns>
    public Task<AddOrderRequestModel> DeleteOrderAsync(Guid id);
}