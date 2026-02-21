using AutoMapper;
using OrderServiceSolution.Application.Models;
using OrderServiceSolution.Domain;

namespace OrderServiceSolution.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Order, GetOrderResponse>();
        
        CreateMap<AddOrderRequestModel, Order>();
    }
}