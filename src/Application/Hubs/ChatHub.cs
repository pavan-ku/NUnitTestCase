using AutoMapper;
using Microsoft.AspNetCore.SignalR;
using Naava.Application.DTO.Message;
using Naava.Application.Helpers;
using Naava.Application.Interfaces;
using Naava.Core.Entities;

namespace Naava.Application.Hubs
{
    public class ChatHub : Hub
    {
        private readonly IMapper _mapper;
        private readonly IChatService _chatService;
        private readonly IUserInfoForChatService _userInfoForChatService;
        public ChatHub(IChatService chatService, IUserInfoForChatService userInfoForChatService,
            IMapper mapper)
        {
            _chatService = chatService;
            _userInfoForChatService = userInfoForChatService;
            _mapper = mapper;
        }

        public override async Task OnConnectedAsync()
        {
            await Clients.Caller.SendAsync("UserConnected");
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            var user = (Guid)_chatService.GetUserByConnectionId(Context.ConnectionId);
            _chatService.RemoveUserFromList(user);
            await DisplayOnlineUsers();

            await base.OnDisconnectedAsync(exception);
        }

        public async Task AddUserConnectionId(Guid userId)
        {
            var context = Context;
            _chatService.AddUserConnectinId(userId, Context.ConnectionId);
            await DisplayOnlineUsers();
            //  await DisplayAllUsers();
        }


        public async Task CreatePrivateChat(MessageRequest message)
        {
            MessageResponse messageResponse = new();
            var toConnectionId = await _chatService.GetConnectionIdByUser(message.ToId);
            var msg = _chatService.ManageChat(message, Context.ConnectionId);
            // await Groups.AddToGroupAsync(toConnectionId, privateGroupName);
            if (toConnectionId == null) return;
            _mapper.Map(message, messageResponse);
            List<UserInfoForChat>? user = (List<UserInfoForChat>?)_userInfoForChatService.GetUserInfo(Context.ConnectionId, FilterConditionHelper.GetInstance().GetFilterCondition("UserId", message.SenderId.ToString())).Entity;
            messageResponse.SenderName = user.FirstOrDefault().FirstName;
            await Clients.Client(toConnectionId).SendAsync("NewPrivateMessage", messageResponse);
        }

        private async Task DisplayOnlineUsers()
        {
            var onlineUsers = _chatService.GetOnlineUsers(Context.ConnectionId);

            await Clients.All.SendAsync("OnlineUsers", onlineUsers);
        }

        public async Task SendPaymentResponse(Guid userId, object response)
        {
            var toConnectionId = await _chatService.GetConnectionIdByUser(userId);
            await Clients.Client(toConnectionId).SendAsync("PaymentResponse", response);
        }



        private string GetPrivateGroupName(string from, string to)
        {
            // from: john, to: david  "david-john"
            var stringCompare = string.CompareOrdinal(from, to) < 0;
            return stringCompare ? $"{from}-{to}" : $"{to}-{from}";
        }
    }
}
