using AutoMapper;
using Naava.Application.DTO.IssueProducts;
using Naava.Core.Entities;
using Newtonsoft.Json;

namespace Naava.Application.Mappers
{
    public class IssueProductMapperProfile : Profile
    {
        public IssueProductMapperProfile()
        {
            CreateMap<IssueProductsRequest, IssueProducts>();
            CreateMap<IssueProducts, IssueProductResponse>();
        }
    }
    public class IssueProductResponseProfile : Profile
    {
        public IssueProductResponseProfile()
        {
            CreateMap<IssueProducts, IssueProductResponse>().
                ForMember(dest => dest.SupplementaryProducts, opt => opt.MapFrom(src => JsonConvert.DeserializeObject(src.SupplementaryProducts)));
        }
    }
    public class IssueProductRequestProfile : Profile
    {
        public IssueProductRequestProfile()
        {
            CreateMap<IssueProductsRequest, IssueProducts>().
                ForMember(dest => dest.SupplementaryProducts, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.SupplementaryProducts)));
        }
    }
}
