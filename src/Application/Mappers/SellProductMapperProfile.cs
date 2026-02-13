using AutoMapper;
using Naava.Application.DTO.ShopProduct;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class SellProductMapperProfile : Profile
    {
        public SellProductMapperProfile()
        {
            CreateMap<ShopProduct, ShopProductRequest>().ReverseMap();
            CreateMap<ShopProduct, ShopProductResponse>().ReverseMap();
        }
    }
}
