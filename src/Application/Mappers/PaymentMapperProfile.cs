using AutoMapper;
using Naava.Application.DTO.Payment;
using Naava.Core.Entities;
using System.Text.Json;

namespace Naava.Application.Mappers
{
    public class PaymentMapperProfile : Profile
    {
        public PaymentMapperProfile()
        {
            CreateMap<CancelRequest, CancelledInfo>();
            CreateMap<DeclineRequest, DeclinedInfo>();
            CreateMap<SuccessRequest, SuccessfulInfo>();
            CreateMap<Payment, PaymentResponse>()
                .ForMember(dest => dest.PaymentDetailInfo, opt => opt.MapFrom((src, _) => JsonSerializer.Deserialize<PaymentInfo>(src.PaymentDetailInfo)));
        }
    }
}
