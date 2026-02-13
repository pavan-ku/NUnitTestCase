using AutoMapper;
using Naava.Application.DTO.TenantPaymentNEmailDetails;
using Naava.Core.Entities;
using System.Text.Json;

namespace Naava.Application.Mappers
{
    public class TenantPaymentNEmailDetailsMapperProfile : Profile
    {
        public TenantPaymentNEmailDetailsMapperProfile()
        {
            CreateMap<TenantPaymentNEmailDetailsRequest, TenantPaymentNEmailDetails>()
                .ForMember(dest => dest.PaymentGatewayDetails, opt => opt.MapFrom((src, _) => JsonSerializer.Serialize(src.PaymentGatewayDetails)))
                .ForMember(dest => dest.EmailDetails, opt =>
                    opt.MapFrom((src, _) => JsonSerializer.Serialize(src.EmailDetails)));
            CreateMap<TenantPaymentNEmailDetails, TenantPaymentNEmailDetailsResponse>()
                .ForMember(dest => dest.PaymentGatewayDetails, opt => opt.MapFrom((src, _) => JsonSerializer.Deserialize<PaymentGatewayDetails>(src.PaymentGatewayDetails)))
                .ForMember(dest => dest.EmailDetails, opt =>
                    opt.MapFrom((src, _) => JsonSerializer.Deserialize<EmailDetails>(src.EmailDetails)));

        }
    }
}
