using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.User;
using Naava.Application.DTO.UserPipeline;
using Naava.Application.Helpers;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.Core.Entities;
using Naava.Core.Enums;
using Naava.Infrastructure.Repository.Interfaces;
using Naava.Infrastructure.Specifications;
using Naava.Infrastructure.Specifications.Interfaces;
using Newtonsoft.Json;
using Serilog;
using System.Linq.Expressions;

namespace Naava.Application.Services
{
    public class UserPipelineService : IUserPipelineSevice
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IUserService _userService;
        private BaseSpecification<UserPipeline> specification;
        private Expression<Func<UserPipeline, bool>> expression;
        private Expression<Func<User, bool>> userExpression;
        private BaseSpecification<User> userSpecification;

        private const string AlreadyExistsStr = "UserPipeline already exists";
        private const string DoesNotExistStr = "UserPipeline does not exist";
        private int pageSize = 10;
        private int pageNumber = 1;
        public UserPipelineService(IRepositoryFactory repositoryFactory,
             IMapper mapper, IUserService userService)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;

            _userService = userService;
            userExpression = v => v.IsDeleted != true;
            userSpecification = new BaseSpecification<User>(userExpression);

        }

        private ISpecification<UserPipeline> GetSpecification(Expression<Func<UserPipeline, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<UserPipeline>(expression);
            specification.IncludeExp = p => p.Include(o => o.Pipeline);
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
        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create new Background Check {@model}", model);
            UserPipelineResponse? Response = new();
            expression = v => v.IsDeleted != true;
            UserPipeline? userPipeline = new();
            specification = new BaseSpecification<UserPipeline>(expression);
            UserResponse userResponse = new UserResponse();
            var message = string.Empty;
            var Request = (UserPipelineRequest)model;
            var existinguserpipeline = await _repositoryFactory.GetRepository<UserPipeline>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            var existinguser = (List<UserResponse>)(await _userService.GetAsync(FilterConditionHelper.GetInstance().GetFilterCondition("Id", Request.UserId.ToString()))).APIResponse.data;
            if (existinguserpipeline == 0 && existinguser.Any())
            {

                userPipeline = _mapper.Map<UserPipelineRequest, UserPipeline>(Request);
                await _repositoryFactory.GetRepository<UserPipeline>().AddAsync(userPipeline);

                Response = _mapper.Map<UserPipeline, UserPipelineResponse>(userPipeline);
                Log.Information("UserPipeline created of {@Response}", Response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = userPipeline,
                EntityResponse = Response
            };
            return entityResponseModel;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete UserPipeline with id {@id}", id);
            UserPipelineResponse? Response = new();
            expression = v => v.IsDeleted != true;
            UserPipeline? userPipeline = new();
            specification = new BaseSpecification<UserPipeline>(expression);
            var message = string.Empty;
            var existinguser = _repositoryFactory.GetRepository<UserPipeline>().Find(specification).Where(x => x.Id == id).ToList();

            if (existinguser.Any())
            {
                userPipeline = existinguser.FirstOrDefault();
                userPipeline.IsDeleted = true;
                await _repositoryFactory.GetRepository<UserPipeline>().UpdateAsync(userPipeline);

                Response = _mapper.Map<UserPipeline, UserPipelineResponse>(userPipeline);
                Log.Information("Deleted UserPipeline Response {@Response}", Response);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<UserPipelineResponse> Response = new();
            expression = v => v.IsDeleted != true;
            List<UserPipeline> userpipe = new();

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new UserPipeline(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<UserPipeline>().CountAsync(expression);
            Log.Information("UserPipeline count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                userpipe = _repositoryFactory.GetRepository<UserPipeline>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                Log.Information("List of userpipe from UserPipeline {@userpipe}", userpipe.FirstOrDefault());

                if (userpipe != null)
                {
                    Response = _mapper.Map<List<UserPipeline>, List<UserPipelineResponse>>(userpipe);
                    Log.Information("List of Response from UserPipeline {@Response}", Response.FirstOrDefault());

                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = userpipe,
                EntityResponse = Response
            };
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update current UserPipeline {@model}", model);
            UserPipelineResponse? Response = new();
            expression = v => v.IsDeleted != true;
            UserPipeline? userPipeline = new();
            specification = new BaseSpecification<UserPipeline>(expression);
            var message = string.Empty;
            UserPipelineRequest Request = (UserPipelineRequest)model;
            var existinguser = _repositoryFactory.GetRepository<UserPipeline>().Find(specification).Where(x => x.Id == Request.id).ToList();
            if (existinguser.IsNullOrAny())
            {
                userPipeline = existinguser?.FirstOrDefault();
                userPipeline.UserId = Request.UserId;
                userPipeline.PipelineId = Request.PipelineId;
                userPipeline.StageStatuses = JsonConvert.SerializeObject(Request.StageStatuses);
                if (await _repositoryFactory.GetRepository<UserPipeline>().UpdateAsync(userPipeline))
                {
                    Response = _mapper.Map<UserPipeline, UserPipelineResponse>(userPipeline);
                    Log.Information("Updated UserPipeline Response {@Response}", Response);
                }
                else
                {
                    //Failed to Update
                    message = "Failed to Update";
                };
            }
            else
            {
                message = DoesNotExistStr;
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = userPipeline,
                EntityResponse = Response
            };
        }

        public async Task<EntityResponseModel> GetLeadAgingReportAsync(FilterCondition? filterCondition = null)
        {
            //List<UserPipelineResponse> Response = new();
            List<UserPipeline> userPipelines = new();
            expression = v => v.IsDeleted != true;
            List<LeadAgingReportResponse> leadReport = new();
            specification = new BaseSpecification<UserPipeline>(expression);

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new UserPipeline(), filterCondition);
            }
            userPipelines = _repositoryFactory.GetRepository<UserPipeline>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
            Log.Information("List of userPipelines from UserPipeline {@userPipelines}", userPipelines.FirstOrDefault());
            foreach (var pipeline in userPipelines)
            {
                var stage = pipeline.Stages.Where(opt => opt.Status == StageStatusEnum.Completed).ToList();
                Log.Information("List of stage from UserPipeline {@stage}", stage.FirstOrDefault());

                for (int i = 0; i < stage.Count; i++)
                {
                    if (i == 0)
                    {
                        LeadAgingReportResponse leadstage = new();
                        leadstage.UserId = pipeline.UserId;
                        leadstage.Activity = stage[i].StageId.ToString();
                        leadstage.TimeStamp = stage[i].CreatedDate;
                        leadReport.Add(leadstage);
                        continue;
                    }
                    LeadAgingReportResponse leadstages = new();
                    leadstages.UserId = pipeline.UserId;
                    leadstages.Activity = stage[i].StageId.ToString();
                    leadstages.TimeStamp = stage[i].CreatedDate;
                    leadstages.AgingInstant = stage[i].CreatedDate - stage[i - 1].CreatedDate;
                    leadstages.AgingTotal = stage[i].CreatedDate - stage[i - 1].CreatedDate;
                    leadReport.Add(leadstages);
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(leadReport),
                Entity = null,
                EntityResponse = leadReport
            };
        }

        public async Task<EntityResponseModel?> UpsertAsync(IAuditableRequest model)
        {
            Log.Information("Create Lead Status {@request}", model);
            UserPipelineResponse? Response = new();
            expression = v => v.IsDeleted != true;
            UserPipeline? userPipeline = new();
            specification = new BaseSpecification<UserPipeline>(expression);
            var message = string.Empty;
            var Request = (UserPipelineRequest)model;

            var existingUserpipe = _repositoryFactory.GetRepository<UserPipeline>().Find(specification).Where(x => x.UserId == Request.UserId).ToList();

            var existingUser = _repositoryFactory.GetRepository<User>().Find(userSpecification).Where(x => x.Id == Request.UserId).ToList();
            if (existingUser == null)
            {
                message = "Provide User";
            }
            else
            {
                if (existingUserpipe.Any())
                {
                    userPipeline = existingUserpipe.FirstOrDefault();
                    userPipeline.UserId = Request.UserId;
                    userPipeline.PipelineId = Request.PipelineId;
                    userPipeline.StageStatuses = JsonConvert.SerializeObject(Request.StageStatuses);
                    await _repositoryFactory.GetRepository<UserPipeline>().UpdateAsync(userPipeline);

                    Response = _mapper.Map<UserPipeline, UserPipelineResponse>(userPipeline);
                    Log.Information("Updated UserPipeline Response {@Response}", Response);
                }
                else
                {
                    userPipeline = _mapper.Map<UserPipelineRequest, UserPipeline>(Request);
                    await _repositoryFactory.GetRepository<UserPipeline>().AddAsync(userPipeline);

                    Response = _mapper.Map<UserPipeline, UserPipelineResponse>(userPipeline);
                    Log.Information("UserPipeline created of {@Response}", Response);
                }

            }
            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = userPipeline,
                EntityResponse = Response
            };
            return entityResponseModel;
        }
    }
}
