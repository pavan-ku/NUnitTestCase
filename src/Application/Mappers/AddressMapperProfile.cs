using AutoMapper;
using Naava.Application.DTO.Address;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class AddressMapperProfile : Profile
    {
        public AddressMapperProfile()
        {
            CreateMap<Address, AddressRequest>().ReverseMap();
            CreateMap<Address, AddressResponse>().ReverseMap();

        }

    }
}
