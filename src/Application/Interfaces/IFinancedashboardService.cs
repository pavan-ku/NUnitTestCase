

using Naava.Application.DTO.EntityResponse;
using Naava.Common;

namespace Naava.Application.Interfaces
{
    public interface IFinancedashboardService : IService
    {
        public Task<EntityResponseModel> GetFinanceInDateRange(DateTime StartDate, DateTime EndDate);
        /// <summary>
        /// Gets the matching the filter condition of Finance Dashboard
        /// </summary>
        /// <param name="filterCondition"></param>
        ////<returns>returns a list of Finance Dashboard</returns>
        public Task<EntityResponseModel> GetFinanceDashboard(FilterCondition? filterCondition = null);

    }
}
