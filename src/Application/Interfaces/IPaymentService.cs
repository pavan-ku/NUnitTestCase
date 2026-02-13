using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;

namespace Naava.Application.Interfaces
{
    public interface IPaymentService : IService
    {
        /// <summary>
        /// Get the Session Token
        /// </summary>
        /// <param name="model"></param>
        /// <returns>returns the value of Session Token</returns>
        Task<EntityResponseModel> GetSessionToken(IAuditableRequest model);
        /// <summary>
        /// Get the Gateway Cancel Response
        /// </summary>
        /// <param name="model"></param>
        /// <returns>returns Gateway Cancel Response</returns>
        Task<string> GatewayCancelResponse(IAuditableRequest model);
        /// <summary>
        /// Get the Gateway Redirect Response
        /// </summary>
        /// <param name="model"></param>
        /// <returns>returns the Gateway Redirect Response</returns>
        Task<string> GatewayRedirectResponse(IAuditableRequest model);
        /// <summary>
        /// Get the Gateway Decline Response
        /// </summary>
        /// <param name="model"></param>
        /// <returns>returns the Gateway Decline Response</returns>
        Task<string> GatewayDeclineResponse(IAuditableRequest model);
        /// <summary>
        /// Get the checkTimeOut
        /// </summary>
        /// <param name="model"></param>
        /// <returns>returns the checkTimeOut record</returns>
        Task<EntityResponseModel> CheckTimeOut(IAuditableRequest model);
    }
}
