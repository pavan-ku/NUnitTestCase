using AutoMapper;
using Naava.Application.DTO.UserIntake;
using Naava.Core.Entities;
using System.Text.Json;

namespace Naava.Application.Mappers
{
    public class UserIntakeMapperProfile : Profile
    {
        public UserIntakeMapperProfile()
        {
            CreateMap<UserIntakeRequest, UserIntake>().ForMember(dest => dest.SelectService, opt =>
                    opt.MapFrom((src, _) => JsonSerializer.Serialize(src.selectService)));
            CreateMap<UserIntake, UserIntakeResponse>().ForMember(dest => dest.selectService,
                opt => opt.MapFrom((src, _) => JsonSerializer.Deserialize<List<SelectServices>>(src.SelectService)));
        }
    }
}
