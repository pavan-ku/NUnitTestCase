using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;

namespace Naava.Application.Interfaces
{
    public interface IClosureNotesService : IService
    {
        /// <summary>
        /// Create the new record of ClosureNotes
        /// </summary>
        /// <param name="model"></param>
        /// <returns>returns new record of ClosureNotes</returns>
        Task<EntityResponseModel> CreateAsync(IAuditableRequest[] model);
    }
}
