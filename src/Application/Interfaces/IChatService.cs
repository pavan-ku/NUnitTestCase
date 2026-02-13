using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Common;
using Naava.Core.Entities;
using static Naava.Application.Services.ChatService;

namespace Naava.Application.Interfaces
{
    public interface IChatService
    {
        /// <summary>
        /// Gets the chats matching the filter condition
        /// </summary>
        /// <param name="filterCondition"></param>
        /// <returns>returns a list of chats</returns>
        Task<EntityResponseModel> GetChats(FilterCondition? filterCondition = null);
        Task<Chat> CreateAsync(IAuditableRequest model);
        Message Insert(IAuditableRequest message);
        EntityResponseModel AddUserToList(IAuditableRequest userToAdd);
        KeyValuePair<Guid, userInfo>[] GetOnlineUsers(string connectionId);
        Task<string> GetConnectionIdByUser(Guid user);
        void AddUserConnectinId(Guid user, string connectionId);
        Task ManageChat(IAuditableRequest msg, string connectionId);
        void RemoveUserFromList(Guid user);
        Guid GetUserByConnectionId(string connectionId);

        string GetConnectionStringByConnectionId(string connectionId);

    }
}
