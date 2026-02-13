using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.DailyTransactions;
using Naava.Application.DTO.EntityResponse;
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
    public class DailyTransactionsService : IDailyTransactionService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private Expression<Func<DailyTransactions, bool>> expression;
        private BaseSpecification<DailyTransactions> specification;

        private const string AlreadyExistsStr = "DailyTransactions  already exists";
        private const string DoesNotExistStr = "DailyTransactions  does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public DailyTransactionsService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update DailyTransactions {@model}", model);
            DailyTransactionsResponse response = new();
            DailyTransactions dailyTransactions = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            DailyTransactionsRequest request = (DailyTransactionsRequest)model;
            specification = new BaseSpecification<DailyTransactions>(expression);
            var existingDevice = _repositoryFactory.GetRepository<DailyTransactions>().Find(specification).Where(x => x.Id == request.id).ToList();

            if (existingDevice.IsNullOrAny())
            {
                dailyTransactions = existingDevice.FirstOrDefault();
                _mapper.Map(request, dailyTransactions);
                if (await _repositoryFactory.GetRepository<DailyTransactions>().UpdateAsync(dailyTransactions))
                {
                    response = _mapper.Map<DailyTransactions, DailyTransactionsResponse>(dailyTransactions);
                    Log.Information("Updated DailyTransactions Response {@response}", response);
                }
                else
                {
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
                Entity = dailyTransactions,
                EntityResponse = response
            };
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New CPTCode {@model}", model);
            DailyTransactionsResponse? response = null;
            DailyTransactions dailyTransactions = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var request = (DailyTransactionsRequest)model;
            specification = new BaseSpecification<DailyTransactions>(expression);
            var existingDevice = await _repositoryFactory.GetRepository<DailyTransactions>().Find(specification).Where(x => x.Id == request.id).CountAsync();
            if (existingDevice == 0)
            {
                dailyTransactions = _mapper.Map<DailyTransactionsRequest, DailyTransactions>(request);
                await _repositoryFactory.GetRepository<DailyTransactions>().AddAsync(dailyTransactions);

                response = _mapper.Map<DailyTransactions, DailyTransactionsResponse>(dailyTransactions);
                Log.Information(" CPTCode Created of {@response}", response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(response, message),
                Entity = dailyTransactions,
                EntityResponse = response
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<DailyTransactionsResponse> responses = new();
            List<DailyTransactions> dailyTransactions = new();
            expression = v => v.IsDeleted != true;

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new DailyTransactions(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<DailyTransactions>().CountAsync(expression);
            Log.Information("Naava Task Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                dailyTransactions = _repositoryFactory.GetRepository<DailyTransactions>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (dailyTransactions != null)
                {
                    responses = _mapper.Map<List<DailyTransactions>, List<DailyTransactionsResponse>>(dailyTransactions);
                    Log.Information("List of Daily Transactions Response {@Response}", responses);
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(responses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = dailyTransactions,
                EntityResponse = responses
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete VoluntaryCalls with id {@id}", id);
            DailyTransactionsResponse response = null;
            DailyTransactions dailyTransactions = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<DailyTransactions>(expression);
            var existingDevice = _repositoryFactory.GetRepository<DailyTransactions>().Find(specification).Where(x => x.Id == id).ToList();
            if (existingDevice.IsNullOrAny())
            {
                dailyTransactions = existingDevice.FirstOrDefault();
                dailyTransactions.IsDeleted = true;
                await _repositoryFactory.GetRepository<DailyTransactions>().UpdateAsync(dailyTransactions);

                response = _mapper.Map<DailyTransactions, DailyTransactionsResponse>(dailyTransactions);
                Log.Information(" Deleted VoluntaryCalls Response {@response}", response);
            }
            else
            {
                message = DoesNotExistStr;
            }

            return true;
        }
        #region Private Methods
        private ISpecification<DailyTransactions> GetSpecification(Expression<Func<DailyTransactions, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<DailyTransactions>(expression);
            // specification.IncludeExp = p => p.Include(o => o.Address);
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
