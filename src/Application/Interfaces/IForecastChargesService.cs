using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;

namespace Naava.Application.Interfaces
{
    public interface IForecastChargesService : IService
    {
        /// <summary>
        /// Create the new record of ForecastCharges
        /// </summary>
        /// <param name="models"></param>
        /// <returns>returns new record of ForecastCharges</returns>
        Task<EntityResponseModel> CreateAsync(IAuditableRequest[] models);
        /// <summary>
        /// updating or Creating existing record of ForecastCharges
        /// </summary>
        /// <param name="models"></param>
        /// <returns>returns updated or created record of ForecastCharges</returns>
        Task<EntityResponseModel> UpsertAsync(IAuditableRequest[] requests);


    }
}
