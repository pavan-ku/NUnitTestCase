using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.AzureFunction;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.PatientLeadStatus;
using Naava.Application.DTO.User;
using Naava.Application.Helpers;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.Core.Entities;
using Naava.Core.Enums;
using Naava.Infrastructure.Repository.Interfaces;
using Naava.Infrastructure.Specifications;
using Naava.Infrastructure.Specifications.Interfaces;
using Serilog;
using System.Linq.Expressions;
using System.Security.Claims;

namespace Naava.Application.Services
{
    public class PatientLeadStatusService : IPatientLeadStatusService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IUserService _userService;
        private IHttpContextAccessor _httpContextAccessor;
        public readonly IConfiguration _configuration;
        private readonly IMapper _mapper;

        private BaseSpecification<PatientLeadStatus> specification;
        private Expression<Func<PatientLeadStatus, bool>> expression;
        private Expression<Func<User, bool>> userExpression;
        private BaseSpecification<User> userSpecification;

        private const string AlreadyExistsStr = "UserStatus already exists";
        private const string DoesNotExistStr = "UserStatus does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public PatientLeadStatusService(IRepositoryFactory repositoryFactory, IMapper mapper, IUserService userService,
            IHttpContextAccessor httpContextAccessor, IConfiguration configuration)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;

            _userService = userService;
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;
            userExpression = v => v.IsDeleted != true;
            userSpecification = new BaseSpecification<User>(userExpression);

        }
        private ISpecification<PatientLeadStatus> GetSpecification(Expression<Func<PatientLeadStatus, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<PatientLeadStatus>(expression);
            if (sortField != "none" && !string.IsNullOrEmpty(sortField))
                specification.OrderByDescending = p => p.GetSortOrder(sortField, sortOrder);
            else
                specification.OrderByDescending = p => p.OrderByDescending(p => p.IsDeleted)
                                                   .ThenByDescending(p => p.CreatedDate)
                                                   .ThenByDescending(p => p.Id);
            specification.IsPagingEnabled = true;
            specification.Skip = (pageNumber) * pageSize;
            specification.Take = pageSize;

            return specification;
        }
        public async Task<EntityResponseModel> UpsertAsync(IAuditableRequest request)
        {
            Log.Information("Create Lead Status {@request}", request);
            PatientLeadStatusResponse? Response = new();
            expression = v => v.IsDeleted != true;
            PatientLeadStatus? status = new();
            specification = new BaseSpecification<PatientLeadStatus>(expression);
            var message = string.Empty;

            var Request = (PatientLeadStatusRequest)request;
            var UserStatus = _repositoryFactory.GetRepository<PatientLeadStatus>().Find(specification).Where(x => x.UserId == Request.UserId).ToList();

            var existinguser = _repositoryFactory.GetRepository<User>().Find(userSpecification).Where(x => x.Id == Request.UserId).FirstOrDefault();
            if (existinguser == null)
            {
                message = "provide existing user";
            }
            else
            {
                if (UserStatus.IsNullOrAny())
                {
                    status = UserStatus?.FirstOrDefault();
                    Request.id = status.Id;
                    status.Status = Request.Status;
                    status.IsActive = true;
                    if (await _repositoryFactory.GetRepository<PatientLeadStatus>().UpdateAsync(status))
                    {
                        Response = _mapper.Map<PatientLeadStatus, PatientLeadStatusResponse>(status);
                        Log.Information("Updated Lead Status {@Response}", Response);
                    }
                    else
                    {
                        //Failed to Update
                        message = "Failed to Update";
                    };
                }
                else
                {
                    status = _mapper.Map<PatientLeadStatusRequest, PatientLeadStatus>(Request);
                    await _repositoryFactory.GetRepository<PatientLeadStatus>().AddAsync(status);
                    Response = _mapper.Map<PatientLeadStatus, PatientLeadStatusResponse>(status);
                    Log.Information("Created Lead Status  {@Response}", Response);
                }
            }
            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = status,
                EntityResponse = Response
            };
            return entityResponseModel;
        }
        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<PatientLeadStatusResponse> Response = new();
            expression = v => v.IsDeleted != true;
            List<PatientLeadStatus> statues = new();
            List<UserResponse> Users = new();

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new PatientLeadStatus(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<PatientLeadStatus>().CountAsync(expression);
            Log.Information(" Lead Status Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                statues = _repositoryFactory.GetRepository<PatientLeadStatus>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (statues != null)
                {
                    Response = _mapper.Map<List<PatientLeadStatus>, List<PatientLeadStatusResponse>>(statues);
                    Log.Information(" List of Lead Status Response {@Response}", Response);
                    foreach (var response in Response)
                    {

                        var user = await _repositoryFactory.GetRepository<User>().FindByIdAsync(response.UserId);
                        response.User = _mapper.Map<User, PatientLeadUserResponse>(user);
                    }
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = statues,
                EntityResponse = Response
            };
        }
        public async Task LeadNurturing(IAuditableRequest model)
        {
            PatientLeadStatusRequest request = new();
            List<PatientLeadStatus> statues = new();
            TenantIdRequest tenantIdRequest = (TenantIdRequest)model;
            Log.Information("Checking Lead Statuses", tenantIdRequest.TenantId);

            if (_httpContextAccessor.HttpContext != null)
            {
                if (string.IsNullOrEmpty(_httpContextAccessor.HttpContext.User.FindFirst("connectionString")?.Value!))
                {
                    var userId = new Guid(_httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

                    _httpContextAccessor = await new JWTHelper(_configuration, _repositoryFactory).GetHttpContextAccessor(_httpContextAccessor, userId, tenantIdRequest.TenantId);
                }
            }
            Expression<Func<PatientLeadStatus, bool>> expression = v => v.IsDeleted != true;
            statues = _repositoryFactory.GetRepository<PatientLeadStatus>().Find(GetSpecification(expression)).ToList();
            foreach (var status in statues)
            {
                if (status.Status == PatientLeadStatusEnum.Hot && DateTime.Now.Subtract(status.UpdatedDate).TotalDays >= 10)
                {
                    request.Status = PatientLeadStatusEnum.Warm;
                    request.UserId = status.UserId;
                    var result = await UpsertAsync(request);
                    Log.Information("Updated Lead Status from Hot to Warm {@request}", request);
                }
                if (status.Status == PatientLeadStatusEnum.Warm && DateTime.Now.Subtract(status.UpdatedDate).TotalDays >= 15)
                {
                    request.Status = PatientLeadStatusEnum.Cold;
                    request.UserId = status.UserId;
                    var result = await UpsertAsync(request);
                    Log.Information("Updated Lead Status from Warm to Cold {@request}", request);

                }
            }
        }
        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete current PatientLead with id {@id}", id);
            PatientLeadStatusResponse? Response = new();
            expression = v => v.IsDeleted != true;
            PatientLeadStatus? patient = new();
            specification = new BaseSpecification<PatientLeadStatus>(expression);
            var message = string.Empty;
            var existingPatient = _repositoryFactory.GetRepository<PatientLeadStatus>().Find(specification).Where(x => x.Id == id).ToList();
            if (existingPatient.IsNullOrAny())
            {
                patient = existingPatient?.FirstOrDefault();
                patient.IsDeleted = true;
                await _repositoryFactory.GetRepository<PatientLeadStatus>().UpdateAsync(patient);

                Response = _mapper.Map<PatientLeadStatus, PatientLeadStatusResponse>(patient);
                Log.Information("Deleted PatientLead Response {@Response}", Response);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }
        #region NoTImplemented
        public Task<EntityResponseModel> UpdateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }

        public Task<EntityResponseModel> CreateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }

        #endregion
    }
}
