using AutoMapper;
using Naava.Application.DTO.ReceivedStock;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class ReceivedStockMapperProfile : Profile
    {
        public ReceivedStockMapperProfile()
        {
            CreateMap<ReceivedStockRequest, ReceivedStock>();
            CreateMap<ReceivedStock, ReceivedStockResponse>().IncludeAllDerived().ReverseMap();


        }
    }
}
