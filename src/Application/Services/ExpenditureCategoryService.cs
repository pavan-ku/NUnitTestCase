using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.ExpenditureCategory;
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
    public class ExpenditureCategoryService : IExpenditureCategoryService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<ExpenditureCategory> specification;
        private Expression<Func<ExpenditureCategory, bool>> expression;

        private const string AlreadyExistsStr = "Expenditure Category already exists";
        private const string DoesNotExistStr = "Expenditure Category does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public ExpenditureCategoryService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        #region Public Methods
        public async Task<EntityResponseModel> GetAsync(FilterCondition? filterCondition = null)
        {
            List<ExpenditureCategoryResponse> responses = new();
            List<ExpenditureCategory> expenditureCategories = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new ExpenditureCategory(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<ExpenditureCategory>().CountAsync(expression);
            Log.Information("ExpenditureCategory Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                expenditureCategories = _repositoryFactory.GetRepository<ExpenditureCategory>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (expenditureCategories != null)
                {
                    responses = _mapper.Map<List<ExpenditureCategory>, List<ExpenditureCategoryResponse>>(expenditureCategories);
                    Log.Information("List of ExpenditureCategory Response {@Response}", responses);
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(responses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = expenditureCategories,
                EntityResponse = responses
            };
        }
        public async Task<EntityResponseModel> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New ExpenditureCategory{@model}", model);
            ExpenditureCategoryResponse? response = null;
            ExpenditureCategory expenditureCategory = null;
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var requests = (ExpenditureCategoryRequest)model;
            specification = new BaseSpecification<ExpenditureCategory>(expression);
            var existingDevice = await _repositoryFactory.GetRepository<ExpenditureCategory>().Find(specification).Where(x => x.Id == requests.id).CountAsync();
            if (existingDevice == 0)
            {
                expenditureCategory = _mapper.Map<ExpenditureCategoryRequest, ExpenditureCategory>(requests);
                await _repositoryFactory.GetRepository<ExpenditureCategory>().AddAsync(expenditureCategory);

                response = _mapper.Map<ExpenditureCategory, ExpenditureCategoryResponse>(expenditureCategory);
                Log.Information(" ExpenditureCategory Created of {@response}", response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(response, message),
                Entity = expenditureCategory,
                EntityResponse = response
            };
            return entityResponseModel;
        }
        public async Task<EntityResponseModel> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update current ExpenditureCategory {@model}", model);
            ExpenditureCategoryResponse response = null;
            ExpenditureCategory expenditureCategory = null;
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            ExpenditureCategoryRequest request = (ExpenditureCategoryRequest)model;
            specification = new BaseSpecification<ExpenditureCategory>(expression);
            var existingDevice = _repositoryFactory.GetRepository<ExpenditureCategory>().Find(specification).Where(x => x.Id == request.id).ToList();

            if (existingDevice.IsNullOrAny())
            {
                expenditureCategory = existingDevice.FirstOrDefault();
                expenditureCategory.Category = request.Category;
                expenditureCategory.AccountingCode = request.AccountingCode;
                expenditureCategory.Description = request.Description;

                // device = _mapper.Map<DeviceRequest, Device>(deviceRequest);
                if (await _repositoryFactory.GetRepository<ExpenditureCategory>().UpdateAsync(expenditureCategory))
                {
                    response = _mapper.Map<ExpenditureCategory, ExpenditureCategoryResponse>(expenditureCategory);
                    Log.Information(" Updated ExpenditureCategory Response {@response}", response);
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
                Entity = expenditureCategory,
                EntityResponse = response
            };
        }
        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete ExpenditureCategory with id {@id}", id);
            ExpenditureCategoryResponse response = null;
            ExpenditureCategory expenditureCategory
                = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<ExpenditureCategory>(expression);
            var existingDevice = _repositoryFactory.GetRepository<ExpenditureCategory>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingDevice.IsNullOrAny())
            {
                expenditureCategory = existingDevice.FirstOrDefault();
                expenditureCategory.IsDeleted = true;
                await _repositoryFactory.GetRepository<ExpenditureCategory>().UpdateAsync(expenditureCategory);

                response = _mapper.Map<ExpenditureCategory, ExpenditureCategoryResponse>(expenditureCategory);
                Log.Information("  Deleted ExpenditureCategory Response {@response}", response);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }

        #endregion

        #region Private Methods
        private ISpecification<ExpenditureCategory> GetSpecification(Expression<Func<ExpenditureCategory, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<ExpenditureCategory>(expression);
            //specification.IncludeExp = p => p.Include(o => o.EmployeeRoles);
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
