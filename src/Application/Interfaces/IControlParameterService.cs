using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;

namespace Naava.Application.Interfaces
{
    public interface IControlParameterService : IService
    {
        /// <summary>
        /// Create the new record of Control Parameter
        /// </summary>
        /// <param name="model"></param>
        /// <returns>returns new record of Control Parameter</returns>
        Task<EntityResponseModel> CreateAsync(IAuditableRequest[] model);
        /// <summary>
        /// updating existing record of Control Parameter
        /// </summary>
        /// <param name="model"></param>
        /// <returns>returns updated record of Control Parameter</returns>
        Task<EntityResponseModel> UpdateAsync(IAuditableRequest[] model);
    }
}
