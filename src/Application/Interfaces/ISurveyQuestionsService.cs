using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;

namespace Naava.Application.Interfaces
{
    public interface ISurveyQuestionsService : IService
    {
        /// <summary>
        /// Create the new record of Survey Questions
        /// </summary>
        /// <param name="model"></param>
        /// <returns>returns new record of Survey Questions</returns>
        Task<EntityResponseModel> CreateAsync(IAuditableRequest[] model);
        /// <summary>
        /// updating existing record of Survey Questions
        /// </summary>
        /// <param name="model"></param>
        /// <returns>returns updated record of Survey Questions</returns>
        Task<EntityResponseModel> UpdateAsync(IAuditableRequest[] model);


    }
}
