using AutoMapper;
using Naava.Application.DTO.InterviewDetails;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class InterviewDetailsMapper : Profile
    {
        public InterviewDetailsMapper()
        {
            CreateMap<InterviewDetailsRequest, InterviewDetails>().ReverseMap();
            CreateMap<InterviewDetails, InterviewDetailsResponse>().ReverseMap();
        }
    }
}
