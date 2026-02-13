using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.IssueProducts;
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
    public class IssueProductService : IIssueProductService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IUserService _UserService;
        private BaseSpecification<IssueProducts> specification;
        private Expression<Func<IssueProducts, bool>> expression;

        private const string AlreadyExistsStr = "IssueProducts already exists";
        private const string DoesNotExistStr = "IssueProducts does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public IssueProductService(IRepositoryFactory repositoryFactory,
            IMapper mapper, IUserService UserService)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _UserService = UserService;
        }

        public Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New VoluntaryAppointment {@model}", model);

            IssueProductResponse? response = new();
            IssueProducts? issueProducts = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var request = (IssueProductsRequest)model;
            specification = new BaseSpecification<IssueProducts>(expression);
            var existingDetails = await _repositoryFactory.GetRepository<IssueProducts>().Find(specification).Where(x => x.Id == request.id).CountAsync();
            if (existingDetails == 0)
            {
                issueProducts = _mapper.Map<IssueProductsRequest, IssueProducts>(request);
                await _repositoryFactory.GetRepository<IssueProducts>().AddAsync(issueProducts);

                response = _mapper.Map<IssueProducts, IssueProductResponse>(issueProducts);
                Log.Information("Created VoluntaryAppointment of {@response}", response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(response, message),
                Entity = issueProducts,
                EntityResponse = response
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<IssueProductResponse> responses = new();
            List<IssueProducts> issueProducts = new();
            expression = v => v.IsDeleted != true;

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new IssueProducts(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<IssueProducts>().CountAsync(expression);
            Log.Information("Issue Products Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                issueProducts = _repositoryFactory.GetRepository<IssueProducts>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (issueProducts != null)
                {

                    responses = _mapper.Map<List<IssueProducts>, List<IssueProductResponse>>(issueProducts);
                    foreach (var response in responses)
                    {
                        var userList = (List<UserResponse>)(await _UserService.GetAsync(FilterConditionHelper.GetInstance().GetFilterCondition("UserId", response.UserId.ToString()))).APIResponse.data;
                        response.User = userList.FirstOrDefault();
                    }

                    Log.Information("List of Issue Products Response{@responses}", responses);

                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(responses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = issueProducts,
                EntityResponse = responses
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete VoluntaryCalls with id {@id}", id);

            IssueProductResponse? response = new();
            IssueProducts? issueProducts = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<IssueProducts>(expression);
            var existingDetails = _repositoryFactory.GetRepository<IssueProducts>().Find(specification).Where(x => x.Id == id).ToList();
            if (existingDetails.IsNullOrAny())
            {
                issueProducts = existingDetails?.FirstOrDefault();
                issueProducts.IsDeleted = true;
                await _repositoryFactory.GetRepository<IssueProducts>().UpdateAsync(issueProducts);

                response = _mapper.Map<IssueProducts, IssueProductResponse>(issueProducts);
                Log.Information(" Deleted VoluntaryCalls Response {@response}", response);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }
        #region Private Methods
        private ISpecification<IssueProducts> GetSpecification(Expression<Func<IssueProducts, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<IssueProducts>(expression);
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