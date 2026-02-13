using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Common;

namespace Naava.Application.Interfaces
{
    public interface IUserPipelineSevice : IService
    {
        /// <summary>
        /// Gets the matching of the UserPipeLine filter condition of LeadAgingReport
        /// </summary>
        /// <param name="filterCondition"></param>
        ////<returns>returns a list of LeadAgingReport record</returns>
        Task<EntityResponseModel> GetLeadAgingReportAsync(FilterCondition? filterCondition = null);
        /// <summary>
        /// updating or creating the existing record of UserPipeLine
        /// </summary>
        /// <param name="model"></param>
        /// <returns>returns the updated or Created record of UserPipeLine</returns>
        Task<EntityResponseModel?> UpsertAsync(IAuditableRequest model);
    }
}
