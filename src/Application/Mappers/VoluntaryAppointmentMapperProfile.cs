using AutoMapper;
using Naava.Application.DTO.VoluntaryAppointment;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class VoluntaryAppointmentMapperProfile : Profile
    {
        public VoluntaryAppointmentMapperProfile()
        {
            CreateMap<VoluntaryAppointmentRequest, VoluntaryAppointment>();
            CreateMap<VoluntaryAppointment, VoluntaryAppointmentResponse>().IncludeAllDerived().ReverseMap();

        }
    }
}
