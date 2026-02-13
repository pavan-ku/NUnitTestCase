using AutoMapper;
using Naava.Application.DTO.GoalForRole;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class GoalForRoleMapperProfile : Profile
    {
        public GoalForRoleMapperProfile()
        {
            CreateMap<GoalsForRoleRequest, GoalsForRole>().ReverseMap();
            CreateMap<GoalsForRole, GoalsForRoleResponse>().ReverseMap();

        }
    }
}
