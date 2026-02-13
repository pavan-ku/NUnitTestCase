

using AutoMapper;
using Naava.Application.DTO.DailyTransactions;
using Naava.Application.DTO.Financedashboard;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class DailyTransactionsMapperProfile : Profile
    {
        public DailyTransactionsMapperProfile()
        {
            CreateMap<DailyTransactionsRequest, DailyTransactions>().ReverseMap();
            CreateMap<DailyTransactions, DailyTransactionsResponse>().ReverseMap();
            CreateMap<DailyTransactions, FinancedashboardResponse>().ReverseMap();
        }
    }
}
