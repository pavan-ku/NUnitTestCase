using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;

namespace Naava.Application.Interfaces
{
    public interface IAuthenticateService
    {
        /// <summary>
        /// Login the Application using emailId and password
        /// </summary>
        /// <param name="user"></param>
        /// <returns>returns the new generated Token</returns>

        Task<EntityResponseModel> Login(IAuditableRequest user);
        Task<EntityResponseModel> ForgotPassword(IAuditableRequest model);
        Task<EntityResponseModel> ChangePassword(IAuditableRequest model);

        Task<EntityResponseModel> SetPassword(IAuditableRequest model);
    }
}
