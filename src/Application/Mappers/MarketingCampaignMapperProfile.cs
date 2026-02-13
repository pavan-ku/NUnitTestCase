using AutoMapper;
using Naava.Application.DTO.MarketingCampaign;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class MarketingCampaignMapperProfile : Profile
    {
        public MarketingCampaignMapperProfile()
        {
            CreateMap<MarketingCampaignRequest, MarketingCampaign>();
            CreateMap<MarketingCampaign, MarketingCampaignResponse>().ReverseMap();

        }
    }
}
