using Naava.Application.DTO.EntityResponse;

namespace Naava.Application.Interfaces
{
    public interface ISetGoalService : IService
    {
        Task<EntityResponseModel> FequencyWiselistAsync(string EmployeeId);
    }
}
