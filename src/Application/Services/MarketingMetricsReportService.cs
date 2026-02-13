using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.Interfaces;
using Naava.Common;

namespace Naava.Application.Services
{
    public class MarketingMetricsReportService : IMarketingMetricsReportService
    {
        public Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            throw new NotImplementedException();
        }

        public Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }
    }
}
