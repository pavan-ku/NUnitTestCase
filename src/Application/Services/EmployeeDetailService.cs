using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.AssignRoles;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EmployeeDetail;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.InitiateTraining;
using Naava.Application.DTO.User;
using Naava.Application.DTO.UserRole;
using Naava.Application.Helpers;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.Core.Entities;
using Naava.Infrastructure.Helpers;
using Naava.Infrastructure.Repository.Interfaces;
using Naava.Infrastructure.Specifications;
using Naava.Infrastructure.Specifications.Interfaces;
using Serilog;
using System.Linq.Expressions;

namespace Naava.Application.Services
{
    public class EmployeeDetailService : IEmployeeDetailService
    {
        #region Private Readonly
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IUserService _userService;
        private readonly IUserRoleService _userRoleService;
        private readonly Lazy<IInitiateTrainingService> _initiateTrainingService;
        private BaseSpecification<EmployeeDetail> specification;
        private Expression<Func<EmployeeDetail, bool>> expression;
        private BaseSpecification<UserRole> userRoleSpecification;
        private Expression<Func<UserRole, bool>> userRoleExpression;
        private BaseSpecification<User> userSpecification;
        private Expression<Func<User, bool>> userExpression;
        private BaseSpecification<TaskForRole> taskForRoleSpecification;
        private Expression<Func<TaskForRole, bool>> taskForRoleExpression;

        #endregion
        #region Consts
        private const string AlreadyExistsStr = "EmployeeDetail already exists";
        private const string DoesNotExistStr = "EmployeeDetail does not exist";

        #endregion
        #region Private Variables
        private int pageSize = 10;
        private int pageNumber = 0;
        #endregion

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="unitOfWork"></param>
        /// <param name="mapper"></param>

        public EmployeeDetailService(IRepositoryFactory repositoryFactory, IUserService userService,
            IMapper mapper, IUserRoleService userRoleService, Lazy<IInitiateTrainingService> initiateTrainingService,
            IHttpContextAccessor httpContextAccessor,
            ITaskForRoleService taskForRoleService)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _userService = userService;
            _userRoleService = userRoleService;
            _initiateTrainingService = initiateTrainingService;
            expression = y => y.IsDeleted != true;
            specification = new BaseSpecification<EmployeeDetail>(expression);
            userExpression = v => v.IsDeleted != true;
            taskForRoleExpression = v => v.IsDeleted != true;
            userRoleExpression = v => v.IsDeleted != true;
            userRoleSpecification = new BaseSpecification<UserRole>(userRoleExpression);
            userSpecification = new BaseSpecification<User>(userExpression);
            taskForRoleSpecification = new BaseSpecification<TaskForRole>(taskForRoleExpression);
        }

        #region Public Methods
        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<EmployeeDetailResponse> employeeDetailResponses = new();
            List<EmployeeDetail> employeeDetail = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;

            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new EmployeeDetail(), filterCondition);
            }

            int count = await _repositoryFactory.GetRepository<EmployeeDetail>().CountAsync(expression);

            Log.Information("EmployeeDetail Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize == 0 ? 1 : (count / (double)pageSize), MidpointRounding.ToPositiveInfinity);

            if (count != 0)
            {
                employeeDetail = _repositoryFactory.GetRepository<EmployeeDetail>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                if (employeeDetail.IsNullOrAny())
                {
                    employeeDetailResponses = _mapper.Map<List<EmployeeDetail>,
                                   List<EmployeeDetailResponse>>(employeeDetail);
                    Log.Information(" List of EmployeeDetail Response {@Response}", employeeDetailResponses);
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(employeeDetailResponses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = employeeDetail,
                EntityResponse = employeeDetailResponses
            };
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New EmployeeDetail{@model}", model);
            EmployeeDetailResponse? employeeDetailResponse = new();
            EmployeeDetail? employeeDetail = new();
            var message = string.Empty;
            expression = v => v.IsDeleted != true;
            EmployeeDetailRequest employeeDetailRequest = (EmployeeDetailRequest)model;
            specification = new BaseSpecification<EmployeeDetail>(expression);
            var existingDetail = await _repositoryFactory.GetRepository<EmployeeDetail>().Find(specification).Where(x => x.Id == employeeDetailRequest.id).CountAsync();
            if (existingDetail == 0)
            {
                var userExist = _repositoryFactory.GetRepository<User>().Find(userSpecification).Where(x => x.UserName == employeeDetailRequest.UserEmployeeRequest.Email).ToList();

                if (!userExist.IsNullOrAny())
                {
                    var result = await _userService.CreateAsync(_mapper.Map<UserRequest>(employeeDetailRequest.UserEmployeeRequest));
                    var user = (UserResponse)result.APIResponse.data;
                    employeeDetailRequest.UserId = user.id;
                    if (employeeDetailRequest.BankDetail != null)
                        employeeDetailRequest.BankDetail.UserId = user.id;
                }

                else
                {
                    message = "Email already exist";
                    employeeDetailRequest.UserId = (userExist.FirstOrDefault()).Id;
                    if (employeeDetailRequest.BankDetail != null)
                        employeeDetailRequest.BankDetail.UserId = (userExist.FirstOrDefault()).Id;
                }

                employeeDetail = _mapper.Map<EmployeeDetailRequest, EmployeeDetail>(employeeDetailRequest);
                await _repositoryFactory.GetRepository<EmployeeDetail>().AddAsync(employeeDetail);

                employeeDetailResponse = _mapper.Map<EmployeeDetail, EmployeeDetailResponse>
                     (employeeDetail);
                Log.Information("EmployeeDetail Created of {@employeeDetailResponse}", employeeDetailResponse);
            }

            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(employeeDetailResponse, message),
                Entity = employeeDetail,
                EntityResponse = employeeDetailResponse
            };

            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update current EmployeeDetail {@model}", model);
            EmployeeDetailResponse? employeeDetailResponse = new EmployeeDetailResponse();
            EmployeeDetail? employeeDetail = new();
            UserResponse userResponse = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            EmployeeDetailUpdateRequest employeeDetailRequest = (EmployeeDetailUpdateRequest)model;
            specification = new BaseSpecification<EmployeeDetail>(expression);
            specification.IncludeExp = p => p.Include(a => a.User).ThenInclude(b => b.UserRoles.Where(x => x.IsDeleted != true));

            var existingDetail = _repositoryFactory.GetRepository<EmployeeDetail>().Find(specification).Where(x => x.EmployeeID == employeeDetailRequest.EmployeeID).ToList();

            var previousEmployeeDetailStatus = existingDetail.FirstOrDefault().Status;
            if (existingDetail.IsNullOrAny())
            {
                var userExist = _repositoryFactory.GetRepository<User>().Find(userSpecification).Where(x => x.Id == employeeDetailRequest.UserId).ToList();
                _mapper.Map(userExist.FirstOrDefault(), userResponse);
                if (userExist.IsNullOrAny())
                {
                    if (employeeDetailRequest.UserEmployeeRequest != null)
                    {
                        employeeDetailRequest.UserEmployeeRequest.Id = userExist.FirstOrDefault().Id;
                        var result = await _userService.UpdateAsync(employeeDetailRequest.UserEmployeeRequest);
                        userResponse = (UserResponse)result.APIResponse.data;
                        employeeDetailRequest.UserId = userResponse.id;
                    }
                   var responses = _repositoryFactory.GetRepository<EmployeeDetail>().Find(specification).Where(x => x.EmployeeID == employeeDetailRequest.EmployeeID).ToList();
                    employeeDetail = responses.FirstOrDefault();
                    _mapper.Map(employeeDetailRequest, employeeDetail);
                    if (await _repositoryFactory.GetRepository<EmployeeDetail>().UpdateAsync(employeeDetail))
                    {
                        employeeDetailResponse = _mapper.Map<EmployeeDetail, EmployeeDetailResponse>(employeeDetail);
                        Log.Information(" EmployeeDetail Update of {@employeeDetailResponse}", employeeDetailResponse);
                    }
                    else
                    {
                        //Failed to Update
                        message = "Failed to Update";
                    };

                    employeeDetailResponse.User = userResponse;

                    if (previousEmployeeDetailStatus != employeeDetail.Status && employeeDetail.Status == "Onboarded")
                    {
                        foreach (var item in employeeDetail.User.UserRoles.GetNonNullArray())
                        {
                            taskForRoleSpecification = new BaseSpecification<TaskForRole>(taskForRoleExpression);
                            var data = _repositoryFactory.GetRepository<TaskForRole>().Find(taskForRoleSpecification).Where(x => x.RoleId == item.RoleId).ToList();
                            foreach (var task in data)
                            {
                                InitiateTrainingRequest request = new InitiateTrainingRequest();
                                request.employeeId = employeeDetail.EmployeeID;
                                request.TaskId = task.TaskId;
                                request.status = "";

                                var response = await _initiateTrainingService.Value.CreateAsync(request);

                                Log.Information(" Updated EmployeeDetail Response {@response}", response);
                            }
                        }
                    }

                    else
                    {
                        message = "Initiate Training is not created";
                    }
                }

                else
                {
                    message = "User not exist";
                }
            }

            else
            {
                message = AlreadyExistsStr;
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(employeeDetailResponse, message),
                Entity = employeeDetail,
                EntityResponse = employeeDetailResponse
            };
        }

        public async Task<EntityResponseModel> AssignRoles(AssignRoleRequest Request)
        {
            EmployeeDetailResponse? employeeDetailResponse = new EmployeeDetailResponse();
            EmployeeDetail? employeeDetail = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;

            List<Guid> existingRoleId = new List<Guid>();
            List<Guid> updateRoleId = new List<Guid>();
            List<Guid> rolesToAdd = new List<Guid>();
            List<Guid> rolesToRemove = new List<Guid>();

            specification = new BaseSpecification<EmployeeDetail>(expression);
            specification.IncludeExp = p => p.Include(a => a.User).ThenInclude(b => b.UserRoles.Where(x => x.IsDeleted != true));
            var existingDetail = _repositoryFactory.GetRepository<EmployeeDetail>().Find(specification).Where(x => x.EmployeeID == Request.EmployeeID).ToList();
            if (existingDetail.IsNullOrAny())
            {
                foreach (var userRole in existingDetail.FirstOrDefault().User.UserRoles.GetNonNullArray())
                {
                    existingRoleId.Add(userRole.RoleId);
                }

                foreach (var roleId in Request.RoleId.GetNonNullArray())
                {
                    updateRoleId.Add(new Guid(roleId));
                }

                rolesToAdd = updateRoleId.Except(existingRoleId).ToList();
                rolesToRemove = existingRoleId.Except(updateRoleId).ToList();

                foreach (var item in rolesToAdd)
                {
                    UserRoleRequest request = new();
                    request.UserId = existingDetail.FirstOrDefault().User.Id;
                    request.RoleId = item;
                    request.StartDate = (DateTime)(Request.StartDate != null ? Request.StartDate : DateTime.UtcNow);
                    await _userRoleService.CreateAsync(request);
                }

                foreach (var item in rolesToRemove)
                {
                    var userRoles = _repositoryFactory.GetRepository<UserRole>().Find(userRoleSpecification).Where(x => (x.UserId == existingDetail.FirstOrDefault().User.Id) && (x.RoleId == item)).ToList();
                    await _userRoleService.DeleteAsync(userRoles.FirstOrDefault().Id);
                }

                var response = _repositoryFactory.GetRepository<EmployeeDetail>().Find(specification).Where(x => x.EmployeeID == Request.EmployeeID).ToList();
                employeeDetail = response.FirstOrDefault();
                employeeDetailResponse = _mapper.Map<EmployeeDetail, EmployeeDetailResponse>(employeeDetail);
                Log.Information("AssignRoles Response {@employeeDetailResponse}", employeeDetailResponse);
            }

            else
            {
                message = DoesNotExistStr;
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(employeeDetailResponse, message),
                Entity = employeeDetail,
                EntityResponse = employeeDetailResponse
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete EmployeeDetail {@id}", id);
            EmployeeDetailResponse employeeDetailResponse = null;
            EmployeeDetail employeeDetail = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<EmployeeDetail>(expression);
            var existingRole = _repositoryFactory.GetRepository<EmployeeDetail>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingRole.IsNullOrAny())
            {
                employeeDetail = existingRole.FirstOrDefault();
                employeeDetail.IsDeleted = true;
                await _repositoryFactory.GetRepository<EmployeeDetail>().UpdateAsync(employeeDetail);
                employeeDetailResponse = _mapper.Map<EmployeeDetail, EmployeeDetailResponse>(employeeDetail);
                Log.Information("Check the Response which has been Deleted from current EmployeeDetail {@employeeDetailResponse}", employeeDetailResponse);
            }

            else
            {
                message = DoesNotExistStr;
            }

            return true;
        }

        public async Task<EntityResponseModel> CompleteOnboarding(IAuditableRequest Request)
        {
            EmployeeDetailResponse? employeeDetailResponse = new EmployeeDetailResponse();
            EmployeeDetail? employeeDetail = new();
            EmployeeOnboardingRequest employeeOnboardingRequest = (EmployeeOnboardingRequest)Request;
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<EmployeeDetail>(expression);
            var existingDetail = _repositoryFactory.GetRepository<EmployeeDetail>().Find(specification).Where(x => x.EmployeeID == employeeOnboardingRequest.EmployeeID).ToList();
            var previousEmployeeDetailStatus = existingDetail.FirstOrDefault().Status;

            if (existingDetail.IsNullOrAny())
            {
                employeeDetail = existingDetail.FirstOrDefault();
                employeeDetail.Status = employeeOnboardingRequest.Status;

                await _repositoryFactory.GetRepository<EmployeeDetail>().UpdateAsync(employeeDetail);
                employeeDetailResponse = _mapper.Map<EmployeeDetail, EmployeeDetailResponse>(employeeDetail);

                Log.Information(" EmployeeDetail status Updated of {@employeeDetailResponse}", employeeDetailResponse);
                if (previousEmployeeDetailStatus != employeeDetail.Status && employeeDetail.Status == "Onboarded")
                {
                    foreach (var item in employeeDetail.User.UserRoles)
                    {
                        taskForRoleSpecification = new BaseSpecification<TaskForRole>(taskForRoleExpression);
                        var data = _repositoryFactory.GetRepository<TaskForRole>().Find(taskForRoleSpecification).Where(x => x.RoleId == item.RoleId).ToList();
                        foreach (var task in data)
                        {
                            InitiateTrainingRequest request = new InitiateTrainingRequest();
                            request.employeeId = employeeDetail.EmployeeID;
                            request.TaskId = task.TaskId;
                            request.status = "";
                            var response = await _initiateTrainingService.Value.CreateAsync(request);
                            Log.Information(" Created Initiate training {@response}", response);
                        }
                    }
                }

                else
                {
                    message = "Initiate Training is not created";
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(employeeDetailResponse, message),
                Entity = employeeDetail,
                EntityResponse = employeeDetailResponse
            };
        }
        #endregion

        #region Private Methods
        private ISpecification<EmployeeDetail> GetSpecification(Expression<Func<EmployeeDetail, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<EmployeeDetail>(expression);
            specification.IncludeExp = p => p.Include(o => o.User)
                               .ThenInclude(u => u.UserRoles.Where(u => u.IsDeleted != true))
                                 .ThenInclude(f => f.Role).Include(o => o.User)
                            .ThenInclude(a => a.UserAddresses).ThenInclude(b => b.Address).Include(b => b.BankDetail);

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
        #endregion
    }
}