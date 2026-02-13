using AutoMapper;
using Naava.Application.DTO.CancellationCharges;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class CancellationChargesMapperProfile : Profile
    {
        public CancellationChargesMapperProfile()
        {
            CreateMap<CancellationCharges, CancellationChargesRequest>().ReverseMap();
            CreateMap<CancellationCharges, CancellationChargesResponse>().ReverseMap();
        }
    }
}
