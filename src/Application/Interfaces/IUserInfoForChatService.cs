
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.UserInfoForChat;
using Naava.Common;

namespace Naava.Application.Interfaces
{
    public interface IUserInfoForChatService
    {
        /// <summary>
        /// Gets the matching record of the UserInfoForchat filter condition
        /// </summary>
        /// <param name="filterCondition"></param>
        ////<returns>returns a list of UserInfo</returns>
        EntityResponseModel GetUserInfo(string connectionId, FilterCondition? filterCondition = null);
        /// <summary>
        /// Create the new record of UserInfoForChat
        /// </summary>
        /// <param name="model"></param>
        /// <returns>returns new record of UserInfoForChat</returns>
        EntityResponseModel Create(IAuditableRequest model);
        /// <summary>
        /// updating existing record of UserInfoOfChat
        /// </summary>
        /// <param name="model"></param>
        /// <returns>returns updated record of UserInfoOfChat</returns>
        EntityResponseModel Update(IAuditableRequest model);
        /// <summary>
        /// get the SynchronizeUserList
        /// </summary>
        /// <param name="model"></param>
        /// <returns>returns the record of SynchronizeUserList of UserInfoOfChat</returns>
        Task<List<UserInfoForChatRequest>> SynchronizeUserList(IAuditableRequest model);
    }
}
