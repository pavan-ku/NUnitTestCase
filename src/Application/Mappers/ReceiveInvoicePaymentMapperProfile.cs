using AutoMapper;
using Naava.Application.DTO.ReceiveInvoicePayment;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class ReceiveInvoicePaymentMapperProfile : Profile
    {
        public ReceiveInvoicePaymentMapperProfile()
        {
            CreateMap<ReceiveInvoicePaymentRequest, ReceiveInvoicePayment>().ReverseMap();
            CreateMap<ReceiveInvoicePayment, ReceiveInvoicePaymentResponse>().ReverseMap();
            CreateMap<ReceiveInvoicePayment, InvoiceResponse>().ReverseMap();
        }
    }
}
