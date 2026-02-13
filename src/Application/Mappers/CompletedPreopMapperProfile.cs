using AutoMapper;
using Naava.Application.DTO.CompletedPreOp;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class CompletedPreopMapperProfile : Profile
    {
        public CompletedPreopMapperProfile()
        {
            CreateMap<CompletedPreOpRequest, CompletedPreOp>();
            CreateMap<CompletedPreOp, CompletedPreopResponse>().IncludeAllDerived().ReverseMap();
        }
    }
}
