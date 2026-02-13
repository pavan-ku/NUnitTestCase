using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.FeedBack;
using Naava.Application.DTO.User;
using Naava.Application.Helpers;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.Core.Entities;
using Naava.Infrastructure.Repository.Interfaces;
using Naava.Infrastructure.Specifications;
using Naava.Infrastructure.Specifications.Interfaces;
using Serilog;
using System.Linq.Expressions;

namespace Naava.Application.Services
{
    public class FeedBackService : IFeedBackService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IUserService _UserService;
        private Expression<Func<FeedBack, bool>> expression;
        private BaseSpecification<FeedBack> specification;

        private const string AlreadyExistsStr = "FeedBack already exists";
        private const string DoesNotExistStr = "feedback does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public FeedBackService(IRepositoryFactory repositoryFactory,
            IMapper mapper, IUserService UserService)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _UserService = UserService;
        }

        public async Task<EntityResponseModel> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update Current FeedBack{@model}", model);
            FeedBackResponse response = null;
            FeedBack feedback = null;
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            FeedBackRequest request = (FeedBackRequest)model;
            specification = new BaseSpecification<FeedBack>(expression);
            var existingDevice = _repositoryFactory.GetRepository<FeedBack>().Find(specification).Where(x => x.Id == request.id).ToList();

            if (existingDevice.IsNullOrAny())
            {
                feedback = existingDevice.FirstOrDefault();
                feedback.Rating = request.Rating;
                feedback.Comments = request.Comments;
                if (await _repositoryFactory.GetRepository<FeedBack>().UpdateAsync(feedback))
                {
                    response = _mapper.Map<FeedBack, FeedBackResponse>(feedback);
                    Log.Information(" Updated FeedBack Response {@FeedBack}", response);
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
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(response, message),
                Entity = feedback,
                EntityResponse = response
            };
        }

        public async Task<EntityResponseModel> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New FeedBack{@model}", model);

            FeedBackResponse? response = new();
            FeedBack? feedback = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var request = (FeedBackRequest)model;
            specification = new BaseSpecification<FeedBack>(expression);
            var existingDevice = await _repositoryFactory.GetRepository<FeedBack>().Find(specification).Where(x => x.Id == request.id).CountAsync();
            if (existingDevice == 0 && request.Rating <= 5)
            {
                feedback = _mapper.Map<FeedBackRequest, FeedBack>(request);
                await _repositoryFactory.GetRepository<FeedBack>().AddAsync(feedback);

                response = _mapper.Map<FeedBack, FeedBackResponse>(feedback);
                Log.Information("FeedBack Created of {@response}", response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(response, message),
                Entity = feedback,
                EntityResponse = response
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel> GetAsync(FilterCondition? filterCondition = null)
        {
            List<FeedBackResponse> responses = new();
            List<FeedBack> feedBacks = new();
            expression = v => v.IsDeleted != true;

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new FeedBack(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<FeedBack>().CountAsync(expression);
            Log.Information("FeedBack Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                feedBacks = _repositoryFactory.GetRepository<FeedBack>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (feedBacks != null)
                {
                    responses = _mapper.Map<List<FeedBack>, List<FeedBackResponse>>(feedBacks);
                    foreach (var res in responses)
                    {
                        var userdetails = (List<UserResponse>)(await _UserService.GetAsync(FilterConditionHelper.GetInstance().GetFilterCondition("Id", res.UserID.ToString()))).APIResponse.data;
                        res.User = userdetails.FirstOrDefault();
                    }
                    Log.Information(" List of FeedBack Response {@Response}", responses);
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(responses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = feedBacks,
                EntityResponse = responses
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete FeedBack with id {@id}", id);
            FeedBackResponse response = new();
            FeedBack? feedBack = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<FeedBack>(expression);
            var existingDevice = _repositoryFactory.GetRepository<FeedBack>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingDevice.IsNullOrAny())
            {
                feedBack = existingDevice.FirstOrDefault();
                feedBack.IsDeleted = true;
                await _repositoryFactory.GetRepository<FeedBack>().UpdateAsync(feedBack);

                response = _mapper.Map<FeedBack, FeedBackResponse>(feedBack);
                Log.Information(" Deleted FeedBack Response {@response}", response);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }
        #region Private Methods
        private ISpecification<FeedBack> GetSpecification(Expression<Func<FeedBack, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<FeedBack>(expression);
            //specification.IncludeExp = p => p.Include(o => o.Addresses);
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