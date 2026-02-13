using AutoMapper;
using Naava.Application.DTO.AppointmentSlots;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class AppointmentSlotsMapperProfile : Profile
    {
        public AppointmentSlotsMapperProfile()
        {
            CreateMap<AppointmentSlotsRequest, AppointmentSlots>();
            CreateMap<AppointmentSlots, AppointmentSlotsResponse>().IncludeAllDerived().ReverseMap();
        }
    }
}
