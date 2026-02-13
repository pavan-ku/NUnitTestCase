using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;

namespace Naava.Application.Interfaces
{
    public interface IAcknowledgeDocumentsService : IService
    {
        /// <summary>
        /// Creating the data for AcknowledgeDocuments
        /// </summary>
        /// <param name="models"></param>
        /// <returns>Create the record of AcknowledgeDocuments</returns>
        Task<EntityResponseModel> CreateAsync(IAuditableRequest[] models);
        /// <summary>
        /// updating the data for AcknowledgeDocuments
        /// </summary>
        /// <param name="models"></param>
        /// <returns>update the record of AcknowledgeDocuments</returns>
        Task<EntityResponseModel> UpdateAsync(IAuditableRequest[] models);
    }
}
