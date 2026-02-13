using AutoMapper;
using Naava.Application.DTO.ProfessionalAssociates;
using Naava.Core.Entities;
using Newtonsoft.Json;

namespace Naava.Application.Mappers
{
    public class ProfessionalAssociateMapperProfile : Profile
    {
        public ProfessionalAssociateMapperProfile()
        {
            CreateMap<ProfessionalAssociateRequest, ProfessionalAssociates>()
                .ForMember(dest => dest.Services, opt => opt.MapFrom((src, _) => JsonConvert.SerializeObject(src.Services)));

            CreateMap<ProfessionalAssociates, ProfessionalAssociateResponse>()
                .ForMember(dest => dest.Services, opt => opt.MapFrom((src, _) => JsonConvert.DeserializeObject(src.Services)));



        }

    }
}
