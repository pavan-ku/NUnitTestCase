using AutoMapper;
using Naava.Application.DTO.RPPayment;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class RPPaymentMapperProfile : Profile
    {
        public RPPaymentMapperProfile()
        {
            CreateMap<RPPaymentRequest, RPPayment>().ReverseMap();
            CreateMap<RPPayment, RPPaymentResponse>().ReverseMap();
        }
    }
}
