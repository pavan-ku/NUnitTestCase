using Naava.Application.DTO.AssignRoles;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;

namespace Naava.Application.Interfaces
{
    public interface IEmployeeDetailService : IService
    {
        /// <summary>
        /// Assign the roles for EmployeeDetails
        /// </summary>
        /// <param name="Request"></param>
        /// <returns>returns the Assign roles record</returns>
        Task<EntityResponseModel> AssignRoles(AssignRoleRequest Request);
        Task<EntityResponseModel> CompleteOnboarding(IAuditableRequest Request);


    }
}
