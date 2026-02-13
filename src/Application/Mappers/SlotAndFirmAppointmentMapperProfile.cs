using AutoMapper;
using Naava.Application.DTO.SlotAndFirmAppointment;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class SlotAndFirmAppointmentMapperProfile : Profile
    {
        public SlotAndFirmAppointmentMapperProfile()
        {
            CreateMap<SlotAndFirmAppointmentRequest, SlotAndFirmAppointment>().ReverseMap();
            CreateMap<SlotAndFirmAppointment, SlotAndFirmAppointmentResponse>().ReverseMap();
        }
    }
}
