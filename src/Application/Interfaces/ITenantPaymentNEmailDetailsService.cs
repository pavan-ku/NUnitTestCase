using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;

namespace Naava.Application.Interfaces
{
    public interface ITenantPaymentNEmailDetailsService : IService
    {
        Task<EntityResponseModel?> UpsertAsync(IAuditableRequest model);
    }
}
