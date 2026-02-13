using AutoMapper;
using Naava.Application.DTO.IntakeAndFinance;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class IntakeAndFinanceMapperProfile : Profile
    {
        public IntakeAndFinanceMapperProfile()
        {
            CreateMap<IntakeAndFinanceRequest, IntakeAndFinance>().ReverseMap();
            CreateMap<IntakeAndFinanceResponse, IntakeAndFinance>().ReverseMap();
        }
    }
}
