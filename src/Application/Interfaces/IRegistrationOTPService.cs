using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;

namespace Naava.Application.Interfaces
{
    public interface IRegistrationOTPService : IService
    {
        Task<EntityResponseModel> SendOTPAsync(IAuditableRequest model);
        EntityResponseModel VerifyOTP(IAuditableRequest model);
    }
}
