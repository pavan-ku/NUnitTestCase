using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;

namespace Naava.Application.Interfaces
{
    public interface IPatientLeadStatusService : IService
    {
        /// <summary>
        /// updating or creating existing record of PatientLeadStatus
        /// </summary>
        /// <param name="models"></param>
        /// <returns>returns updated or Created record of PatientLeadStatus</returns>
        Task<EntityResponseModel> UpsertAsync(IAuditableRequest request);
        /// <summary>
        /// Get the LeadNurturing record
        /// </summary>
        /// <param name="models"></param>
        /// <returns>returns LeadNurturing record</returns>
        Task LeadNurturing(IAuditableRequest model);
    }
}
