using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Common;

namespace Naava.Application.Interfaces
{
    public interface IService
    {
        /// <summary>
        /// Updating the existing record
        /// </summary>
        /// <param name="model"></param>
        ////<returns>returns the updated record</returns>
        Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model);
        /// <summary>
        /// Create the new record
        /// </summary>
        /// <param name="model"></param>
        ////<returns>returns the new record</returns>
        Task<EntityResponseModel?> CreateAsync(IAuditableRequest model);
        /// <summary>
        /// Gets the matching the filter condition
        /// </summary>
        /// <param name="filterCondition"></param>
        ////<returns>returns a list of record</returns>
        Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null);
        /// <summary>
        /// delete the existing record
        /// </summary>
        /// <param name="id"></param>
        ////<returns>returns the deleted record</returns>
        Task<bool> DeleteAsync(int id);
    }
}
