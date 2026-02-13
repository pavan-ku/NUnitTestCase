using AutoMapper;
using Naava.Application.DTO.SuperBill;
using Naava.Core.Entities;
using Naava.Core.Enums;

namespace Naava.Application.Mappers
{
    public class SuperBillMapperProfile : Profile
    {
        public SuperBillMapperProfile()
        {
            CreateMap<SuperBillRequest, SuperBill>().ReverseMap();
            CreateMap<SuperBill, SuperBillReceivePaymentResponse>().ReverseMap();
            CreateMap<SuperBill, SuperBillResponse>()
                .ForMember(dest => dest.TotalAmount, opt => opt.MapFrom(y => y.ReceivePayments.Sum(a => a.Total)))
                .ForMember(dest => dest.TotalPaidAmount, opt => opt.MapFrom(y => y.ReceivePayments.SelectMany(rp => rp.RPPayments).Where(rpp => rpp.Payment.PaymentStatus == PaymentStatusEnum.Successful).Sum(r => r.Amount)));
        }
    }
}
