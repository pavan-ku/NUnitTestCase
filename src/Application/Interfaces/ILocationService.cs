
using Naava.Application.DTO.AzureFunction;
using Naava.Application.DTO.EntityResponse;

namespace Naava.Application.Interfaces
{
    public interface ILocationService : IService
    {
        Task<EntityResponseModel?> GetforvaAsync(TenantIdRequest model);
    }
}
