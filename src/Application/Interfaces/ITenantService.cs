using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.Tenant;
using Naava.Common;
using Naava.Core.Entities;

namespace Naava.Application.Interfaces
{
    public interface ITenantService
    {
        /// <summary>
        /// Get the record of Tenant by UserId
        /// </summary>
        /// <returns>returns the record of Tenant by userId</returns>
        Task<Tenant> GetTenantByUserId();
        /// <summary>
        /// updating existing record of Tenant
        /// </summary>
        /// <param name="model"></param>
        /// <returns>returns updated record of Tenant</returns>
        Task<EntityResponseModel> UpdateAsync(TenantRequest model);
        /// <summary>
        /// Create the new record of Tenant
        /// </summary>
        /// <param name="model"></param>
        /// <returns>returns new record of Tenant</returns>
        Task<EntityResponseModel> CreateAsync(TenantRequest model);
        /// <summary>
        /// Gets the matching the filter condition of Tenant
        /// </summary>
        /// <param name="filterCondition"></param>
        ////<returns>returns a list of Tenant record</returns>
        Task<EntityResponseModel> GetAsync(FilterCondition? filterCondition = null);
        /// <summary>
        /// delete the existing record of Tenant
        /// </summary>
        /// <param name="id"></param>
        ////<returns>returns the Tenant record deleted Successfully</returns>
        Task<bool> DeleteAsync(int id);
        /// <summary>
        /// Create the new record of the Tenant
        /// </summary>
        /// <param name="tenant"></param>
        /// <returns>returns new record of the Tenant</returns>
        Task<bool> CreateDbAsync(Tenant tenant);
    }
}
