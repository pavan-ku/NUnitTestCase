using AutoMapper;
using Naava.Application.DTO.BusinessAddress;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class BusinessAddressMapperProfile : Profile
    {
        public BusinessAddressMapperProfile()
        {
            CreateMap<BusinessAddressRequest, BusinessAddress>().ReverseMap();
            CreateMap<BusinessAddress, BusinessAddressResponse>().ReverseMap();

        }
    }
}
