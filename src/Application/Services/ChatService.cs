using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.Chat;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.Message;
using Naava.Application.Helpers;
using Naava.Application.Hubs;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.Core.Entities;
using Naava.Infrastructure.Repository.Interfaces;
using Naava.Infrastructure.Specifications;
using Naava.Infrastructure.Specifications.Interfaces;
using Serilog;
using System.Linq.Expressions;
using System.Security.Claims;

namespace Naava.Application.Services
{
    public class ChatService : IChatService
    {
        private readonly IMapper _mapper;
        private readonly IRepositoryFactory _repositoryFactory;
        public readonly IMongoDbRepository<Chat> _repository;
        private readonly IHubContext<ChatHub> _hubContext;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserService _applicationUserService;
        private Expression<Func<Chat, bool>> expression;
        private BaseSpecification<Chat> specification;
        private Expression<Func<User, bool>> userExpression;
        private BaseSpecification<User> userSpecification;
        private const string chatAlreadyExistsStr = "Chat  already exists";
        private const string chatDoesNotExistStr = "Chat does not exist";
        private const string idStr = "id";
        private string connectionString = "";
        private Tenant tenant;
        private int pageSize = 100;
        private int pageNumber = 0;
        #region
        //        private filterbody= {
        //    "filterModels": [
        //      [
        //        {
        //          "Key": "user1",
        //          "Value": "a",
        //          "Type": "e",
        //          "Combination": 1
        //        },
        //{
        //          "Key": "user2",
        //          "Value": "b",
        //          "Type": "e",
        //          "Combination": 1
        //        }

        //      ],
        //[{
        //          "Key": "user1",
        //          "Value": "b",
        //          "Type": "e",
        //          "Combination": 1
        //        },
        //{
        //    "Key": "user2",
        //          "Value": "a",
        //          "Type": "e",
        //          "Combination": 1
        //        }]
        //    ],
        //    "combination": [2],
        //    "pageSize": 10,
        //    "pageNumber": 0,
        //    "sortField": "none",
        //    "sortOrder": 1
        //  };
        #endregion

        public record userInfo
        {
            public string name { get; set; }
            public Guid tenantId { get; set; }
            public string connectionId { get; set; }
            public string connectionString { get; set; }
        }
        private static Dictionary<Guid, userInfo> Users = new Dictionary<Guid, userInfo>();
        public ChatService(
            IMapper mapper, IMongoDbRepository<Chat> repository, IRepositoryFactory repositoryFactory,
            IHttpContextAccessor httpContextAccessor,
            IUserService userService, IHubContext<ChatHub> hubContext)
        {
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _applicationUserService = userService;
            _repository = repository;
            _repositoryFactory = repositoryFactory;

            specification = new BaseSpecification<Chat>(expression);
            userExpression = v => v.IsDeleted != true;
            userSpecification = new BaseSpecification<User>(userExpression);
            _hubContext = hubContext;
        }
        /// <summary>
        /// Gets the chats matching the filter condition
        /// </summary>
        /// <param name="filterCondition"></param>
        /// <returns>returns a list of chats</returns>
        public async Task<EntityResponseModel> GetChats(FilterCondition? filterCondition = null)
        {
            List<Chat> chats = new List<Chat>();
            List<ChatResponse> chatResponse = new List<ChatResponse>();
            var userId = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new Chat(), filterCondition);
            }
            if (userId != null)
            {
                connectionString = _httpContextAccessor.HttpContext.User.FindFirst("mongoConnectionString")?.Value;
            }
            chats = _repository.Find(GetSpecification(expression, sortField, sortOrder), connectionString).ToList();
            chatResponse = _mapper.Map<List<Chat>, List<ChatResponse>>(chats);
            foreach (var item in chatResponse)
            {
                if (item.User1.ToString() == userId)
                {
                    var result = _repositoryFactory.GetRepository<User>().Find(userSpecification).Where(x => x.Id == item.User2).ToList();
                    item.With = result.FirstOrDefault().FirstName;
                }
                else if (item.User2.ToString() == userId)
                {
                    var result = _repositoryFactory.GetRepository<User>().Find(userSpecification).Where(x => x.Id == item.User1).ToList();
                    if (result.Count != 0)
                    {
                        item.With = result.FirstOrDefault().FirstName;
                    }
                    else
                    {
                        item.With = "User has been Deleted";
                    }
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(chatResponse, string.Empty),
                Entity = chats,
                EntityResponse = chatResponse
            };
        }

        public async Task<Chat> CreateAsync(IAuditableRequest model)
        {
            TimeSpan currentTimeSpanUtc = DateTime.Now.TimeOfDay;
            DateTime currentDateTimeUtc = DateTime.Now.Date.Add(currentTimeSpanUtc);
            TimeOnly currentTimeUtc = TimeOnly.FromDateTime(currentDateTimeUtc);
            Chat chat = new Chat();
            _mapper.Map(model, chat);
            if (chat.Messages != null)
            {
                foreach (var message in chat.Messages)
                {
                    message.Date = DateOnly.FromDateTime(DateTime.Now.Date);
                    message.Time = currentTimeUtc;
                }
            }
            var result = _repository.Insert(chat, connectionString);
            return result;
        }

        public Message Insert(IAuditableRequest request)
        {
            MessageRequest messageRequest = (MessageRequest)request;
            Message message = _mapper.Map<MessageRequest, Message>(messageRequest);
            TimeSpan currentTimeSpanUtc = DateTime.Now.TimeOfDay;
            DateTime currentDateTimeUtc = DateTime.Now.Date.Add(currentTimeSpanUtc);
            TimeOnly currentTimeUtc = TimeOnly.FromDateTime(currentDateTimeUtc);

            message.Date = DateOnly.FromDateTime(DateTime.Now.Date);
            message.Time = currentTimeUtc;
            var filter = Builders<Chat>.Filter.Eq(c => c.Id, messageRequest.ChatId);
            var update = Builders<Chat>.Update.Push(c => c.Messages, message);

            var result = _repository.UpdateOneAsync(filter, update, connectionString);
            return message;
        }

        public async Task ManageChat(IAuditableRequest msg, string connectionId)
        {
            MessageRequest messageRequest = (MessageRequest)msg;
            List<FilterModel> filterModelsList1 = new();
            List<FilterModel> filterModelsList2 = new();

            filterModelsList1.Add(new FilterModel
            {
                Key = "User1",
                Value = messageRequest.SenderId.ToString(),
                Combination = FilterCombination.And,
                Type = "e"
            });
            filterModelsList1.Add(new FilterModel
            {
                Key = "User2",
                Value = messageRequest.ToId.ToString(),
                Combination = FilterCombination.And,
                Type = "e"
            });
            filterModelsList2.Add(new FilterModel
            {
                Key = "User1",
                Value = messageRequest.ToId.ToString(),
                Combination = FilterCombination.And,
                Type = "e"
            });
            filterModelsList2.Add(new FilterModel
            {
                Key = "User2",
                Value = messageRequest.SenderId.ToString(),
                Combination = FilterCombination.And,
                Type = "e"
            });
            FilterCondition filterCondition = new()
            {
                FilterModels = new List<FilterModel[]> { filterModelsList1.ToArray(), filterModelsList2.ToArray() },
                PageNumber = 0,
                PageSize = 10,
                Combination = new FilterCombination[] { FilterCombination.Or },
            };
            connectionString = GetConnectionStringByConnectionId(connectionId);
            var chat = (List<Chat>?)(await GetChats(filterCondition)).Entity;
            if (chat.IsNullOrAny())
            {
                messageRequest.ChatId = chat.FirstOrDefault().Id;
                var result = Insert(msg);
            }
            else
            {
                ChatRequest request = new();
                request.User1 = messageRequest.ToId;
                request.User2 = messageRequest.SenderId;
                List<MessageRequest> list = new List<MessageRequest>();
                list.Add(messageRequest);
                request.Messages = list;
                var response = await CreateAsync(request);

            }
        }

        public EntityResponseModel AddUserToList(IAuditableRequest userToAdd)
        {
            ChatUserRequest chatUserRequest = (ChatUserRequest)userToAdd;
            string message = "";
            lock (Users)
            {
                if (!Users.Any(x => x.Key == chatUserRequest.UserId))
                {

                    var result = _applicationUserService.GetAsync(FilterConditionHelper.GetInstance().GetFilterCondition("Id", chatUserRequest.UserId.ToString()));
                    var response = (List<User>?)result.Result.Entity;
                    if (response.IsNullOrAny())
                    {
                        Users.Add(chatUserRequest.UserId, new userInfo()
                        {
                            connectionId = null,
                            tenantId = new Guid(_httpContextAccessor.HttpContext.User.FindFirst("tenantId")?.Value),
                            name = response.FirstOrDefault().FirstName,
                            connectionString = _httpContextAccessor.HttpContext.User.FindFirst("mongoConnectionString")?.Value
                        });
                    }
                    else
                    {
                        message = "User is not available";
                    }
                }
                else
                {
                    message = "User already registered";
                }
                return new EntityResponseModel
                {
                    APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(true, message),
                    Entity = null,
                    EntityResponse = null
                };
            }

        }
        public void AddUserConnectinId(Guid userId, string connectionId)
        {
            lock (Users)
            {
                if (Users.ContainsKey(userId))
                {
                    Users[userId].connectionId = connectionId;
                }
            }
        }

        public Guid GetUserByConnectionId(string connectionId)
        {
            lock (Users)
            {
                return Users.Where(x => x.Value.connectionId == connectionId).Select(x => x.Key).FirstOrDefault();
            }
        }
        public string GetConnectionStringByConnectionId(string connectionId)
        {
            lock (Users)
            {
                return Users.Where(x => x.Value.connectionId == connectionId).Select(x => x.Value.connectionString).FirstOrDefault();
            }
        }
        public async Task<string> GetConnectionIdByUser(Guid user)
        {
            lock (Users)
            {
                return Users.Where(x => x.Key == user).Select(x => x.Value.connectionId).FirstOrDefault();
            }
        }

        public void RemoveUserFromList(Guid user)
        {
            lock (Users)
            {
                if (Users.ContainsKey(user))
                {
                    Users.Remove(user);
                }
            }
        }

        public KeyValuePair<Guid, userInfo>[] GetOnlineUsers(string connectionId)
        {
            var tenantId = Users.Where(x => x.Value.connectionId == connectionId).Select(x => x.Value.tenantId).FirstOrDefault();

            List<(Guid Key, userInfo Value)> userList = Users.Where(x => x.Value.tenantId == tenantId).OrderBy(x => x.Key).Select(x => (x.Key, x.Value)).ToList();
            lock (Users)
            {
                var userNameList1 = Users.OrderBy(x => x.Key).Select(x => x).ToArray();

                return userNameList1;
            }
        }



        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete Chat{@id}", id);
            return true;
        }
        #region Private Methods
        private ISpecification<Chat> GetSpecification(Expression<Func<Chat, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<Chat>(expression);
            specification.IncludeExp = p => p.Include(o => o.Messages);
            //if (sortField != "none" && !string.IsNullOrEmpty(sortField))
            //    specification.OrderByDescending = p => p.GetSortOrder(sortField, sortOrder);
            //else
            //    specification.OrderByDescending = p => p.OrderByDescending(p => p.IsDeleted)
            //                                       .ThenByDescending(p => p.CreatedDate)
            //                                       .ThenByDescending(p => p.Id);
            specification.IsPagingEnabled = true;
            specification.Skip = (pageNumber) * pageSize;
            specification.Take = pageSize;

            return specification;
        }
        #endregion
    }
}
