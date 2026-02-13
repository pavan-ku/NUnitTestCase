using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace Naava.Application.Hubs
{
    public class DefaultUserIdProvider : IUserIdProvider
    {
        public virtual string? GetUserId(HubConnectionContext connection)
        {
            return connection.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }
    }
}
