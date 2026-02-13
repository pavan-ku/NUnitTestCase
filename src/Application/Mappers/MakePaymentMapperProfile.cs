using AutoMapper;
using Naava.Application.DTO.MakePayment;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class MakePaymentMapperProfile : Profile
    {
        public MakePaymentMapperProfile()
        {
            CreateMap<MakePaymentRequest, MakePayment>();
            CreateMap<MakePayment, MakePaymentResponse>().IncludeAllDerived().ReverseMap();

        }
    }
}
