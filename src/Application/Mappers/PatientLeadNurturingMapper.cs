using AutoMapper;
using Naava.Application.DTO.PatientLeadNurturing;
using Naava.Core.Entities;
using Newtonsoft.Json;

namespace Naava.Application.Mappers
{
    public class PatientLeadNurturingMapper : Profile
    {
        public PatientLeadNurturingMapper()
        {
            CreateMap<PatientLeadNurturingRequest, PatientLeadNurturing>();
            CreateMap<PatientLeadNurturing, PatientLeadNurturingResponse>();
        }
    }
    public class PatientLeadNurturingRequestProfile : Profile
    {
        public PatientLeadNurturingRequestProfile()
        {
            CreateMap<PatientLeadNurturingRequest, PatientLeadNurturing>().
                ForMember(dest => dest.Hot, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.Hot))).
                ForMember(dest => dest.Warm, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.Warm))).
                ForMember(dest => dest.Cold, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.Cold)));
        }
    }
    public class PatientLeadNurturingResponseProfile : Profile
    {
        public PatientLeadNurturingResponseProfile()
        {
            CreateMap<PatientLeadNurturing, PatientLeadNurturingResponse>().
                ForMember(dest => dest.Hot, opt => opt.MapFrom(src => GetStatusesList(src.Hot))).
                ForMember(dest => dest.Cold, opt => opt.MapFrom(src => GetStatusesList(src.Cold))).
                ForMember(dest => dest.Warm, opt => opt.MapFrom(src => GetStatusesList(src.Warm)));
        }
        private List<Status> GetStatusesList(string StatusesJson)
        {
            var Statuses = JsonConvert.DeserializeObject<List<Status>>(StatusesJson);
            return Statuses;
        }
    }
}
