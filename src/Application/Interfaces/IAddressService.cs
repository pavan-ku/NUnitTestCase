using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;

namespace Naava.Application.Interfaces
{
    public interface IAddressService : IService
    {
        /// <summary>
        /// updating existing record of address
        /// </summary>
        /// <param name="models"></param>
        /// <returns>returns updated record of address</returns>
        Task<EntityResponseModel> UpdateAsync(IAuditableRequest[] models);
        /// <summary>
        /// Create the new record of address
        /// </summary>
        /// <param name="models"></param>
        /// <returns>returns new record of address</returns>
        Task<EntityResponseModel> CreateAsync(IAuditableRequest[] models);
    }
}
