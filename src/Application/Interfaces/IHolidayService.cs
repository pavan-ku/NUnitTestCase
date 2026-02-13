using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;

namespace Naava.Application.Interfaces
{
    public interface IHolidayService : IService
    {
        /// <summary>
        /// Create the new record of Holiday
        /// </summary>
        /// <param name="models"></param>
        /// <returns>returns new record of Holiday</returns>
        Task<EntityResponseModel> Create(IAuditableRequest[] models);

        Task<EntityResponseModel> GetFederalHolidays(int year);
    }
}
