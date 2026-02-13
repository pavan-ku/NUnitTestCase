using AutoMapper;
using Naava.Application.DTO.NaavaTask;
using Naava.Core.Entities;
using System.Text.Json;

namespace Naava.Application.Mappers
{
    public class NaavaTaskMapperProfile : Profile
    {
        public NaavaTaskMapperProfile()
        {
            CreateMap<NaavaTaskRequest, NaavaTask>();
            CreateMap<NaavaTask, NaavaTaskResponse>();
            CreateMap<NaavaTask, NaavaTaskFileResponse>().ForMember(dest => dest.resources, opt => opt.MapFrom((src, _) =>
               JsonSerializer.Deserialize<List<HireFile>>(src.Resources)));
        }
    }
}
