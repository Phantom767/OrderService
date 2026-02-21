using AutoMapper;
using ProductService.Api.Models;
using ProductService.Api.ModelProduct;

namespace ProductService.Api.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Product, GetProductResponse>();
        
        CreateMap<AddProductRequestModel, Product>();
    }
}