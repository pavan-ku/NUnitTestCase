using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;

namespace Naava.Application.Interfaces
{
    public interface ICareScheduleService : IService
    {
        /// <summary>
        /// Create the new record of CareSchedule
        /// </summary>
        /// <param name="models"></param>
        /// <returns>returns new record of CareSchedule</returns>
        Task<EntityResponseModel> CreateAsync(IAuditableRequest[] model);
        /// <summary>
        /// updating or creating existing record of CareSchedule
        /// </summary>
        /// <param name="requests"></param>
        /// <returns>returns updated or created record of CareSchedule</returns>

        Task<EntityResponseModel> UpsertAsync(IAuditableRequest[] requests);


    }
}
