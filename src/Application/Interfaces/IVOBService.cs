using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;

namespace Naava.Application.Interfaces
{
    public interface IVOBService : IService
    {
        /// <summary>
        /// updating or creating the existing record of vob
        /// </summary>
        /// <param name="request"></param>
        /// <returns>returns updated or created record of vob</returns>
        Task<EntityResponseModel> UpsertAsync(IAuditableRequest request);
    }
}
