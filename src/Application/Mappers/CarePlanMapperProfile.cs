using AutoMapper;
using Naava.Application.DTO.CarePlan;
using Naava.Core.Entities;
using System.Text.Json;

namespace Naava.Application.Mappers
{
    public class CarePlanMapperProfile : Profile
    {
        public CarePlanMapperProfile()
        {
            CreateMap<CarePlanRequest, CarePlan>()
                .ForMember(dest => dest.CareDetails, opt => opt.MapFrom((src, _) => JsonSerializer.Serialize(src.CareDetails)))
                .ForMember(dest => dest.PreOpRequirements, opt =>
                    opt.MapFrom((src, _) => JsonSerializer.Serialize(src.PreOpRequirements)));

            CreateMap<CarePlan, CarePlanResponse>()
                .ForMember(dest => dest.CareDetails, opt => opt.MapFrom((src, _) =>
                JsonSerializer.Deserialize<List<Care>>(src.CareDetails)))

             .ForMember(dest => dest.PreOpRequirements, opt => opt.MapFrom((src, _) => JsonSerializer.Deserialize<List<PreOp>>(src.PreOpRequirements)));
        }
    }
}
