using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.IncomeCategories;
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
    public class IncomeCategoriesService : IIncomeCategoriesService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<IncomeCategories> specification;
        private Expression<Func<IncomeCategories, bool>> expression;

        private const string AlreadyExistsStr = "Income category already exists";
        private const string DoesNotExistStr = "Income category does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public IncomeCategoriesService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        public async Task<EntityResponseModel> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update current IncomeCategories {@model}", model);

            IncomeCategoriesResponse? incomeCategoriesResponse = new();
            IncomeCategories? incomeCategories = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            IncomeCategoriesRequest incomeCategoriesRequest = (IncomeCategoriesRequest)model;
            specification = new BaseSpecification<IncomeCategories>(expression);
            var existingIncome = _repositoryFactory.GetRepository<IncomeCategories>().Find(specification).Where(x => x.Id == incomeCategoriesRequest.id).ToList();

            if (existingIncome.IsNullOrAny())
            {
                incomeCategories = existingIncome?.FirstOrDefault();
                incomeCategories.Category = incomeCategoriesRequest.Category;
                incomeCategories.AccountingCode = incomeCategoriesRequest.AccountingCode;
                incomeCategories.Description = incomeCategoriesRequest.Description;
                if (await _repositoryFactory.GetRepository<IncomeCategories>().UpdateAsync(incomeCategories))
                {
                    incomeCategoriesResponse = _mapper.Map<IncomeCategories, IncomeCategoriesResponse>(incomeCategories);
                    Log.Information(" Updated IncomeCategories Response {@incomeCategoriesResponse}", incomeCategoriesResponse);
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
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(incomeCategoriesResponse, message),
                Entity = incomeCategories,
                EntityResponse = incomeCategoriesResponse
            };
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New IncomeCategories{@model}", model);
            IncomeCategoriesResponse? incomeCategoriesResponse = new();
            IncomeCategories? incomeCategories = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var incomeCategoriesRequest = (IncomeCategoriesRequest)model;
            specification = new BaseSpecification<IncomeCategories>(expression);
            var existingIncome = await _repositoryFactory.GetRepository<IncomeCategories>().Find(specification).Where(x => x.Id == incomeCategoriesRequest.id).CountAsync();
            if (existingIncome == 0)
            {
                incomeCategories = _mapper.Map<IncomeCategoriesRequest, IncomeCategories>(incomeCategoriesRequest);
                await _repositoryFactory.GetRepository<IncomeCategories>().AddAsync(incomeCategories);

                incomeCategoriesResponse = _mapper.Map<IncomeCategories, IncomeCategoriesResponse>(incomeCategories);
                Log.Information(" Created IncomeCategories of {@Response}", incomeCategoriesResponse);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(incomeCategoriesResponse, message),
                Entity = incomeCategories,
                EntityResponse = incomeCategoriesResponse
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<IncomeCategoriesResponse> incomeCategoriesResponses = new();
            List<IncomeCategories> incomeCategories = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new IncomeCategories(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<IncomeCategories>().CountAsync(expression);
            Log.Information("IncomeCategories Count  {@Count}", count);

            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                incomeCategories = _repositoryFactory.GetRepository<IncomeCategories>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (incomeCategories != null)
                {
                    incomeCategoriesResponses = _mapper.Map<List<IncomeCategories>, List<IncomeCategoriesResponse>>(incomeCategories);
                    Log.Information("List of IncomeCategories Response {@Response}", incomeCategoriesResponses);
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(incomeCategoriesResponses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = incomeCategories,
                EntityResponse = incomeCategoriesResponses
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete IncomeCategories with id {@id}", id);
            IncomeCategoriesResponse? incomeCategoriesResponse = new();
            IncomeCategories? incomeCategories = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<IncomeCategories>(expression);
            var existingIncome = _repositoryFactory.GetRepository<IncomeCategories>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingIncome.IsNullOrAny())
            {
                incomeCategories = existingIncome?.FirstOrDefault();
                incomeCategories.IsDeleted = true;
                await _repositoryFactory.GetRepository<IncomeCategories>().UpdateAsync(incomeCategories);

                incomeCategoriesResponse = _mapper.Map<IncomeCategories, IncomeCategoriesResponse>(incomeCategories);
                Log.Information("Deleted IncomeCategories Response {@incomeCategoriesResponse}", incomeCategoriesResponse);

            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }
        #region Private Methods
        private ISpecification<IncomeCategories> GetSpecification(Expression<Func<IncomeCategories, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<IncomeCategories>(expression);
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
