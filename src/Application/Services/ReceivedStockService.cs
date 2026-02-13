using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.ReceivedStock;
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
    public class ReceivedStockService : IReceivedStock
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<ReceivedStock> specification;
        private Expression<Func<ReceivedStock, bool>> expression;

        private const string AlreadyExistsStr = "ReceivedStock already exists";
        private const string DoesNotExistStr = "ReceivedStock does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public ReceivedStockService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        public Task<EntityResponseModel> UpdateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New ReceivedStock {@model}", model);

            ReceivedStockResponse? response = new();
            ReceivedStock? receivedStock = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var request = (ReceivedStockRequest)model;
            specification = new BaseSpecification<ReceivedStock>(expression);
            var existingDetails = await _repositoryFactory.GetRepository<ReceivedStock>().Find(specification).Where(x => x.Id == request.id).CountAsync();
            if (existingDetails == 0)
            {
                receivedStock = _mapper.Map<ReceivedStockRequest, ReceivedStock>(request);
                await _repositoryFactory.GetRepository<ReceivedStock>().AddAsync(receivedStock);

                response = _mapper.Map<ReceivedStock, ReceivedStockResponse>(receivedStock);
                Log.Information("ReceivedStock created of {@response}", response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(response, message),
                Entity = receivedStock,
                EntityResponse = response
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<ReceivedStockResponse> responses = new();
            List<ReceivedStock> receivedStocks = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new ReceivedStock(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<ReceivedStock>().CountAsync(expression);
            Log.Information("ReceivedStock count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                receivedStocks = _repositoryFactory.GetRepository<ReceivedStock>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                Log.Information("List of receivedStocks from ReceivedStock {@receivedStocks}", receivedStocks.FirstOrDefault());

                if (receivedStocks != null)
                {
                    responses = _mapper.Map<List<ReceivedStock>, List<ReceivedStockResponse>>(receivedStocks);
                    Log.Information("List of ReceivedStock responses {@responses}", responses.FirstOrDefault());

                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(responses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = receivedStocks,
                EntityResponse = responses
            };
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }
        #region Private Methods
        private ISpecification<ReceivedStock> GetSpecification(Expression<Func<ReceivedStock, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<ReceivedStock>(expression);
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
