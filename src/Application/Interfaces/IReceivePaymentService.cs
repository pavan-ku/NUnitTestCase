using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;

namespace Naava.Application.Interfaces
{
    public interface IReceivePaymentService : IService
    {
        /// <summary>
        /// Create the new record of ReceivePayment
        /// </summary>
        /// <param name="models"></param>
        /// <returns>returns new record of ReceivePayment</returns>
        Task<EntityResponseModel?> CreateAsync(IAuditableRequest[] models);

    }
}
