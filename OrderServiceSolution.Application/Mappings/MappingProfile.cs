namespace OrderServiceSolution.Application.Mappings;

using AutoMapper;
using OrderServiceSolution.Application.Models;
using OrderServiceSolution.Domain;

/// <summary> </summary>
public class MappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="MappingProfile"/> class.</summary>
    public MappingProfile()
    {
        CreateMap<Order, GetOrderResponse>().ReverseMap();
        CreateMap<AddOrderRequestModel, Order>().ReverseMap();
    }
}