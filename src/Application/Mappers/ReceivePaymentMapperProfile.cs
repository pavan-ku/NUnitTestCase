using AutoMapper;
using Naava.Application.DTO.ReceivePayment;
using Naava.Core.Entities;
using Naava.Core.Enums;

namespace Naava.Application.Mappers
{
    public class ReceivePaymentMapperProfile : Profile
    {
        public ReceivePaymentMapperProfile()
        {
            CreateMap<ReceivedPaymentRequest, ReceivePayment>().ReverseMap();
            CreateMap<ReceivePayment, ReceivedPaymentResponse>().ReverseMap();
            CreateMap<ReceivePayment, ReceivedPaymentSuperbillResponse>()
                .ForMember(dest => dest.PaidAmount, opt => opt.MapFrom(y => y.RPPayments.Where(rp => rp.Payment.PaymentStatus == PaymentStatusEnum.Successful).Sum(a => a.Amount)))
                .ForMember(dest => dest.PaymentStatus, opt => opt.MapFrom(a => (a.RPPayments.Any(s => s.Payment.PaymentStatus == PaymentStatusEnum.Pending)) ? ReceivePaymentStatus.PaymentOngoing : a.PaymentStatus));

        }
    }
}
