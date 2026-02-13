using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;

namespace Naava.Application.Interfaces
{
    public interface ISurveyAnswerService : IService
    {
        /// <summary>
        /// Create the new record of Survey Answer
        /// </summary>
        /// <param name="models"></param>
        /// <returns>returns new record of Survey Answer</returns>
        Task<EntityResponseModel> CreateAsync(IAuditableRequest[] model);
    }
}
