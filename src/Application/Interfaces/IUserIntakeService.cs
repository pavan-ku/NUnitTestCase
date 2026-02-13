using Naava.Application.DTO.EntityResponse;
using Naava.Common;

namespace Naava.Application.Interfaces
{
    public interface IUserIntakeService : IService
    {
        /// <summary>
        /// Gets the matching Reffers of the filter condition in UserIntake
        /// </summary>
        /// <param name="filterCondition"></param>
        ////<returns>returns a list of UserIntake Referrers record</returns>
        Task<EntityResponseModel?> GetReferrersAsync(FilterCondition? filterCondition = null);
    }
}
