using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.AzureFunction;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.UserInfoForChat;
using Naava.Application.Helpers;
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
    public class UserInfoForChatService : IUserInfoForChatService
    {
        private readonly IMapper _mapper;
        private readonly IRepositoryFactory _repositoryFactory;
        public readonly IMongoDbRepository<UserInfoForChat> _repository;
        private IHttpContextAccessor _httpContextAccessor;
        public readonly IConfiguration _configuration;
        private readonly IChatService _chatService;
        Expression<Func<UserTenant, bool>> userTenantexpression;
        Expression<Func<UserInfoForChat, bool>> userExpression;
        private BaseSpecification<UserTenant> userTenantSpecification;
        private BaseSpecification<UserInfoForChat> userSpecification;
        private string? connectionString = "";
        private int pageSize = 10;
        private int pageNumber = 0;

        public UserInfoForChatService(IMapper mapper, IMongoDbRepository<UserInfoForChat> repository, IRepositoryFactory repositoryFactory,
             IHttpContextAccessor httpContextAccessor, IChatService chatService,
            IConfiguration configuration)
        {
            _mapper = mapper;
            _repositoryFactory = repositoryFactory;
            _repository = repository;
            _httpContextAccessor = httpContextAccessor;
            _chatService = chatService;
            userTenantexpression = v => v.IsDeleted != true;
            userExpression = v => v.IsDeleted != true;
            userTenantSpecification = new BaseSpecification<UserTenant>(userTenantexpression);
            userSpecification = new BaseSpecification<UserInfoForChat>(userExpression);
            _configuration = configuration;
        }
        public EntityResponseModel GetUserInfo(string connectionId, FilterCondition? filterCondition = null)
        {
            List<UserInfoForChat> userInfos = new List<UserInfoForChat>();
            List<UserInfoForChatResponse> userInfoForChatResponses = new();
            var userId = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                userExpression = userExpression.GetExpressionFromProperties(new UserInfoForChat(), filterCondition);
            }
            if (userId != null)
            {
                connectionString = _httpContextAccessor.HttpContext?.User.FindFirst("mongoConnectionString")?.Value;
            }
            else
            {
                connectionString = _chatService.GetConnectionStringByConnectionId(connectionId);
            }
            userInfos = _repository.Find(GetSpecification(userExpression, sortField, sortOrder), connectionString).ToList();
            userInfoForChatResponses = _mapper.Map<List<UserInfoForChat>, List<UserInfoForChatResponse>>(userInfos);


            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(userInfoForChatResponses, string.Empty),
                Entity = userInfos,
                EntityResponse = userInfoForChatResponses
            };
        }

        public EntityResponseModel Create(IAuditableRequest? model)
        {
            Log.Information("Create new UserInfoForChat{@model}", model);
            UserInfoForChatResponse? Response = new();
            UserInfoForChat? userInfo = new();
            var message = string.Empty;
            var Request = (UserInfoForChatRequest?)model;
            var existinguserInfos = _repository.Find(userSpecification, connectionString).Where(x => x.UserId == Request.UserId).ToList();

            if (!existinguserInfos.IsNullOrAny())
            {
                userInfo = _mapper.Map<UserInfoForChatRequest, UserInfoForChat>(Request);
                var result = _repository.Insert(userInfo, connectionString);

                Response = _mapper.Map<UserInfoForChat, UserInfoForChatResponse>(userInfo);
                Log.Information(" UserInfo Created of {@Response}", Response);

            }
            else
            {
                message = "UserInfo already exists";
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = userInfo,
                EntityResponse = Response
            };

        }


        public EntityResponseModel Update(IAuditableRequest model)
        {
            Log.Information("Update UserInfoForChat{@model}", model);
            UserInfoForChatResponse? Response = new();
            UserInfoForChat? userInfo = new();
            var message = string.Empty;
            var Request = (UserInfoForChatRequest?)model;
            var existinguserInfos = _repository.Find(userSpecification, connectionString).Where(x => x.UserId == Request.UserId).ToList();

            if (existinguserInfos.IsNullOrAny())
            {
                userInfo = existinguserInfos.FirstOrDefault();
                _mapper.Map(Request, userInfo);
                var result = _repository.Update(userInfo, connectionString);

                Response = _mapper.Map<UserInfoForChat, UserInfoForChatResponse>(userInfo);
                Log.Information(" UserInfo Created of {@Response}", Response);

            }
            else
            {
                message = "UserInfo not exist";
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = userInfo,
                EntityResponse = Response
            };
        }



        public async Task<List<UserInfoForChatRequest>> SynchronizeUserList(IAuditableRequest model)
        {
            List<UserInfoForChatRequest> synchronizedList = new();
            TenantIdRequest tenantIdRequest = (TenantIdRequest)model;
            if (_httpContextAccessor.HttpContext != null)
            {
                if (string.IsNullOrEmpty(_httpContextAccessor.HttpContext.User.FindFirst("connectionString")?.Value!))
                {
                    var userId = new Guid(_httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

                    _httpContextAccessor = await new JWTHelper(_configuration, _repositoryFactory).GetHttpContextAccessor(_httpContextAccessor, userId, tenantIdRequest.TenantId);
                }
            }
            connectionString = _httpContextAccessor.HttpContext?.User.FindFirst("mongoConnectionString")?.Value;
            var mongoUserList = _repository.Find(userSpecification, connectionString).ToList();
            userTenantSpecification.IncludeExp = p => p.Include(o => o.User);
            if (_repositoryFactory.GetRepository<UserTenant>().Find(userTenantSpecification).Any(x => x.TenantId == tenantIdRequest.TenantId))
            {
                var masterList = await _repositoryFactory.GetRepository<UserTenant>().Find(userTenantSpecification).Where(x => x.TenantId == tenantIdRequest.TenantId)
                                .Select(userTenants => new UserInfoForChatRequest
                                {
                                    UserId = userTenants.UserId,
                                    FirstName = userTenants.User.FirstName,
                                    MiddleName = userTenants.User.MiddleName,
                                    LastName = userTenants.User.LastName,
                                }).ToListAsync();
                synchronizedList = masterList
        .Select(masterUser =>
        {
            var secondUser = mongoUserList.FirstOrDefault(s => s.UserId == masterUser.UserId);

            if (secondUser != null && !_mapper.Map<UserInfoForChat>(masterUser).Equals(secondUser))
                Update(masterUser);
            else
                Create(masterUser);
            return masterUser;
        })
        .ToList();

            }
            return synchronizedList;

        }



        #region Private Methods
        private ISpecification<UserInfoForChat> GetSpecification(Expression<Func<UserInfoForChat, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {

            if (expression == null)
                expression = v => v.IsDeleted != true;
            BaseSpecification<UserInfoForChat> specification = new BaseSpecification<UserInfoForChat>(expression);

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
