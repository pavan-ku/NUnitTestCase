using AutoMapper;
using Naava.Application.DTO.ExpenditureCategory;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class ExpenditureCategoryMapperProfile : Profile
    {
        public ExpenditureCategoryMapperProfile()
        {
            CreateMap<ExpenditureCategoryRequest, ExpenditureCategory>();
            CreateMap<ExpenditureCategory, ExpenditureCategoryResponse>().ReverseMap();

        }
    }
}
