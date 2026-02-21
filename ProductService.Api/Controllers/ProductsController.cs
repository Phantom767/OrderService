using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ProductService.Api.Services;
using ProductService.Api.ModelProduct;
using ProductService.Api.Models;

namespace ProductService.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(IProductsService productsService, IMapper mapper) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetProducts()
    {
        return Ok(mapper.Map<IEnumerable<GetProductResponse>>(await productsService.GetProductsAsync()));
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetProductById(Guid id)
    {
        return Ok(mapper.Map<IEnumerable<GetProductResponse>>(await productsService.GetProductByIdAsync(id)));
    }
    [HttpPost]
    public async Task<IActionResult> CreateProduct(AddProductRequestModel productRequestModel)
    {
        var product = mapper.Map<Product>(productRequestModel);
        await productsService.CreateProductsAsync(product);
        var response = mapper.Map<GetProductResponse>(product);
        
        return Ok(mapper.Map<IEnumerable<GetProductResponse>>(
            CreatedAtAction(nameof(GetProducts), new { id = response.Id }, response)));
    }
    [HttpPut]
    public async Task<IActionResult> UpdateProduct(Product orders)
    {
        return Ok(mapper.Map<IActionResult>(await productsService.UpdateProductAsync(orders)));
    }
    [HttpDelete]
    public async Task<IActionResult> DeleteProduct(Product orders)
    {
        return Ok(mapper.Map<IActionResult>(await productsService.DeleteProductAsync(orders)));
    }
}