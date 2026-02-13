using AutoMapper;
using Naava.Application.DTO.UserThemePreference;
using Naava.Core.Entities;
using Newtonsoft.Json;

namespace Naava.Application.Mappers
{
    public class UserPreferenceRequestProfile : Profile
    {
        public UserPreferenceRequestProfile()
        {
            CreateMap<UserThemePreferenceRequest, UserThemePreference>().ForMember(dest => dest.PreferedTheme, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.PreferedTheme)));
        }
    }
    public class UserPreferanceResponseProfile : Profile
    {
        public UserPreferanceResponseProfile()
        {
            CreateMap<UserThemePreference, UserThemePreferenceResponse>().ForMember(dest => dest.PreferedTheme,
              opt => opt.MapFrom(src => GetPreferredList(src.PreferedTheme)));
        }
        private List<ThemeProperty> GetPreferredList(string stageStatusesJson)
        {
            var preferedtheme = JsonConvert.DeserializeObject<List<ThemeProperty>>(stageStatusesJson);
            return preferedtheme;
        }
    }

}
