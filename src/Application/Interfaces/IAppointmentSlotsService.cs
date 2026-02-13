using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;

namespace Naava.Application.Interfaces
{
    public interface IAppointmentSlotsService : IService
    {
        Task<EntityResponseModel?> CreateCustomSlotsAsync(IAuditableRequest model);
        Task<EntityResponseModel?> AppointmentSlotTimeTriggerAsync(IAuditableRequest model);
        Task<EntityResponseModel> GetForVAAsync(IAuditableRequest model);
        Task<EntityResponseModel> UpdateForVAAsync(IAuditableRequest model);
    }
}
