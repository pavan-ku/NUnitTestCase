using AutoMapper;
using Naava.Application.DTO.InsuranceBasicDetail;
using Naava.Core.Entities;
using System.Text.Json;

namespace Naava.Application.Mappers
{
    public class InsuranceBasicDetailMapperProfile : Profile
    {
        public InsuranceBasicDetailMapperProfile()
        {
            CreateMap<InsuranceBasicDetailRequest, InsuranceBasicDetail>();
            //.ForMember(dest => dest.DOB, opt => opt.MapFrom(src => DateOnly.Parse(src.DOB)))
            //   .ForMember(dest => dest.AttachmentsUrl, opt => opt.MapFrom((src,_) => JsonSerializer.Serialize(src.AttachmentsUrl)));

            CreateMap<InsuranceBasicDetail, InsuranceBasicDetailResponse>();

            //    .ForMember(dest => dest.AttachmentsUrl, opt => opt.MapFrom((src,_) => JsonSerializer.Deserialize<List<FileName>>(src.AttachmentsUrl)));

            CreateMap<InsuranceBasicDetail, InsuranceBasicFileDetailsResponse>().
                ForMember(dest => dest.AttachmentsUrl, opt => opt.MapFrom((src, _) => JsonSerializer.Deserialize<List<InsuranceFile>>(src.AttachmentsUrl)));

            // .ForMember(dest => dest.DOB, opt => opt.MapFrom(src => src.DOB.ToString()));
        }
    }


}
