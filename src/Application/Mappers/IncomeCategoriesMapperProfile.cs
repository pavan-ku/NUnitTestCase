using AutoMapper;
using Naava.Application.DTO.IncomeCategories;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class IncomeCategoriesMapperProfile : Profile
    {
        public IncomeCategoriesMapperProfile()
        {
            CreateMap<IncomeCategoriesRequest, IncomeCategories>();
            CreateMap<IncomeCategories, IncomeCategoriesResponse>();
        }
    }
}
