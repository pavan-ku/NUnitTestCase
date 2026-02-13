using AutoMapper;
using Naava.Application.DTO.Chat;
using Naava.Application.DTO.Message;
using Naava.Application.DTO.UserInfoForChat;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class ChatMapperProfile : Profile
    {
        public ChatMapperProfile()
        {
            CreateMap<ChatRequest, Chat>().ReverseMap();
            CreateMap<Chat, ChatResponse>().ReverseMap();

            CreateMap<MessageRequest, Message>().ReverseMap();
            CreateMap<MessageRequest, MessageResponse>().ReverseMap();
            CreateMap<Message, MessageResponse>().ReverseMap();

            CreateMap<UserInfoForChatRequest, UserInfoForChat>().ReverseMap();
            CreateMap<UserInfoForChat, UserInfoForChatResponse>().ReverseMap();
        }
    }
}
