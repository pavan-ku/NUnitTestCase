using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.User;
using Naava.Application.Storage.Helper;
using Naava.Common;

namespace Naava.Application.Interfaces
{
    public interface IUserService
    {
        Task<EntityResponseModel> GetUserByContext();
        /// <summary>
        /// Gets the matching of the user filter condition
        /// </summary>
        /// <param name="filterCondition"></param>
        ////<returns>returns a list of User record</returns>
        Task<EntityResponseModel> GetAsync(FilterCondition? filterCondition);
        /// <summary>
        /// Create the new record of User
        /// </summary>
        /// <param name="model"></param>
        /// <returns>returns new record of User</returns>
        Task<EntityResponseModel> CreateAsync(UserRequest model);
        /// <summary>
        /// updating the existing record of User
        /// </summary>
        /// <param name="model"></param>
        /// <returns>returns the updated record of User</returns>
        Task<EntityResponseModel> UpdateAsync(UpdateUserRequest model);
        /// <summary>
        /// Delete the record of User
        /// </summary>
        /// <param name="id"></param>
        /// <returns>returns deleted record Successfully</returns>
        Task<bool> DeleteAsync(Guid id);
        Task<bool> VerifyAsync(string userName, string password);
        /// <summary>
        /// Check the record of User
        /// </summary>
        /// <param name="model"></param>
        /// <returns>returns the CheckUser record</returns>
        EntityResponseModel CheckUser(CheckExistingUserRequest model);
        public Task<FileDetails> DownloadFileAsync(Guid UserId);
        public Task<string> UpdateProfileAsync(UpdateUserProfile userProfile);
    }
}
