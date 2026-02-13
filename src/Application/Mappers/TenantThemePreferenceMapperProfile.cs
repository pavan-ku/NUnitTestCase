using AutoMapper;
using Naava.Application.DTO.TenantThemePreference;
using Naava.Core.Entities;
using Newtonsoft.Json;


namespace Naava.Application.Mappers
{
    public class TenantPreferenceRequestProfile : Profile
    {
        public TenantPreferenceRequestProfile()
        {
            CreateMap<TenantThemePreferenceRequest, TenantThemePreference>().ForMember(dest => dest.PreferedTheme, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.PreferedTheme)));

        }
    }
    public class TenantPreferenceResponseProfile : Profile
    {
        public TenantPreferenceResponseProfile()
        {
            CreateMap<TenantThemePreference, TenantThemePreferanceResponse>().ForMember(dest => dest.PreferedTheme,
              opt => opt.MapFrom(src => GetPreferredList(src.PreferedTheme)));
        }
        private List<TenantThemeProperty> GetPreferredList(string stageStatusesJson)
        {
            var preferedtheme = JsonConvert.DeserializeObject<List<TenantThemeProperty>>(stageStatusesJson);
            return preferedtheme;
        }
    }


}

