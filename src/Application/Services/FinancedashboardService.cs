using AutoMapper;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.DailyTransactions;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.Financedashboard;
using Naava.Application.Helpers;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.Core.Entities;
using Naava.Infrastructure.Repository.Interfaces;
using Naava.Infrastructure.Specifications;
using Naava.Infrastructure.Specifications.Interfaces;
using Serilog;
using System.Linq.Expressions;

namespace Naava.Application.Services
{
    public class FinancedashboardService : IFinancedashboardService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IDailyTransactionService _dailyTransactionService;
        private Expression<Func<DailyTransactions, bool>> expression;
        private BaseSpecification<DailyTransactions> specification;

        private const string AlreadyExistsStr = "Financedashboard already exists";
        private const string DoesNotExistStr = "Financedashboard does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public FinancedashboardService(IRepositoryFactory repositoryFactory,
            IMapper mapper, IDailyTransactionService dailyTransactionService)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _dailyTransactionService = dailyTransactionService;
        }

        public async Task<EntityResponseModel> GetFinanceInDateRange(DateTime StartDate, DateTime EndDate)
        {
            FinancedashboardResponse financedashboard = new FinancedashboardResponse();
            expression = v => v.IsDeleted != true && v.Date.Date >= StartDate.Date && v.Date.Date <= EndDate.Date;
            var sortField = "none";
            var sortOrder = 1;
            var totalvalue = _repositoryFactory.GetRepository<DailyTransactions>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

            var Income = totalvalue.Where(x => x.CategoriesType == TypeTranasaction.Income).Sum(t => t.Amount);
            var Exepense = totalvalue.Where(y => y.CategoriesType == TypeTranasaction.Expense).Sum(t => t.Amount);
            financedashboard.TotalIncome = Income;
            financedashboard.TotalExpenses = Exepense;
            decimal ProfitorLoss = Income - Exepense;

            if (ProfitorLoss >= 0)
            {
                financedashboard.ProfitOrLoss = "Profit";
                financedashboard.ProfitAmount = ProfitorLoss;
            }
            else
            {
                decimal loss = Exepense - Income;
                financedashboard.ProfitOrLoss = "Loss";
                financedashboard.LossAmount = loss;
            }

            var dailytrans = (List<DailyTransactionsResponse>)(await _dailyTransactionService.GetAsync()).APIResponse.data;
            Log.Information("Get the DailyTransactions details {@dailytrans}", dailytrans);
            var list = dailytrans.Where(a => a.Date.Date >= StartDate.Date && a.Date.Date <= EndDate.Date).ToList();
            financedashboard.DailyTransactions = list;

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(financedashboard),
                Entity = null,
                EntityResponse = financedashboard
            };

        }

        public Task<EntityResponseModel> UpdateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }

        public Task<EntityResponseModel> CreateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }

        public Task<EntityResponseModel> GetAsync(FilterCondition? filterCondition = null)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }
        #region Private Methods
        private ISpecification<DailyTransactions> GetSpecification(Expression<Func<DailyTransactions, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<DailyTransactions>(expression);
            // specification.IncludeExp = p => p.Include(o => o.Address);
            if (sortField != "none" && !string.IsNullOrEmpty(sortField))
                specification.OrderByDescending = p => p.GetSortOrder(sortField, sortOrder);
            else
                specification.OrderByDescending = p => p.OrderByDescending(p => p.IsDeleted)
                                                   .ThenByDescending(p => p.CreatedDate)
                                                   .ThenByDescending(p => p.Id);
            specification.IsPagingEnabled = true;
            specification.Skip = (pageNumber) * pageSize;
            specification.Take = pageSize;

            return specification;
        }
        #endregion

        public async Task<EntityResponseModel> GetFinanceDashboard(FilterCondition? filterCondition = null)
        {
            FinancedashboardResponse financeDashboardResponses = new();
            List<DailyTransactionsResponse> dailyTransactionsResponse = new List<DailyTransactionsResponse>();
            List<DailyTransactions> dailyTransactions1 = new List<DailyTransactions>();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new DailyTransactions(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<DailyTransactions>().CountAsync(expression);
            Log.Information("Get the DailyTransactions Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);

            if (count != 0)
            {
                var TotalIncome = _repositoryFactory.GetRepository<DailyTransactions>().Find(GetSpecification(expression)).ToList();
                var Income = TotalIncome.Where(x => x.CategoriesType == TypeTranasaction.Income).Sum(t => t.Amount);
                var Exepense = TotalIncome.Where(y => y.CategoriesType == TypeTranasaction.Expense).Sum(t => t.Amount);
                financeDashboardResponses.TotalIncome = Income;
                financeDashboardResponses.TotalExpenses = Exepense;
                decimal ProfitorLoss = Income - Exepense;

                if (ProfitorLoss >= 0)
                {
                    financeDashboardResponses.ProfitOrLoss = "Profit";
                    financeDashboardResponses.ProfitAmount = ProfitorLoss;
                }
                else
                {
                    decimal loss = Exepense - Income;
                    financeDashboardResponses.ProfitOrLoss = "Loss";
                    financeDashboardResponses.LossAmount = loss;
                }
                Log.Information("Check the Response for Get current DailyTransactions  {@Response}", financeDashboardResponses);
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(financeDashboardResponses),
                Entity = null,
                EntityResponse = financeDashboardResponses
            };
        }
    }
}
