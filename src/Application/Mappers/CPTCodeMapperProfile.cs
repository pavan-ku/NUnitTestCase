using AutoMapper;
using Naava.Application.DTO.CPTCodes;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class CPTCodeMapperProfile : Profile
    {
        public CPTCodeMapperProfile()
        {
            CreateMap<CPTCodesRequest, CPTCodes>();
            CreateMap<CPTCodes, CPTCodeResponse>();

        }
    }
}
