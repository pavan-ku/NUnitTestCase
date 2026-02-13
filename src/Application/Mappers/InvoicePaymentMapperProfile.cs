using AutoMapper;
using Naava.Application.DTO.InvoicePayment;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class InvoicePaymentMapperProfile : Profile
    {
        public InvoicePaymentMapperProfile()
        {
            CreateMap<InvoicePaymentRequest, InvoicePayment>().ReverseMap();
            CreateMap<InvoicePayment, InvoicePaymentResponse>().ReverseMap();

        }
    }
    //public class InvoiceResponseMapperProfile : Profile
    //{
    //    public InvoiceResponseMapperProfile()
    //    {
    //        CreateMap<InvoicePayment, InvoicePaymentResponse>().
    //            ForMember(dest => dest.invoi, opt => opt.MapFrom(src => JsonConvert.DeserializeObject(src.SocialMedias)));

    //    }
    //}

}
