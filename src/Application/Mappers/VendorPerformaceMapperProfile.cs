using AutoMapper;
using Naava.Application.DTO.VendorPerformance;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class VendorPerformaceMapperProfile : Profile
    {
        public VendorPerformaceMapperProfile()
        {
            CreateMap<VendorPerformanceRequest, VendorPerformance>().ReverseMap();
            CreateMap<VendorPerformance, VendorPerformanceResponse>().ReverseMap();

        }
    }
}
