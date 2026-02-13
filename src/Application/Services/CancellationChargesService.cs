using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.CancellationCharges;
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
    public class CancellationChargesService : ICancellationChargesService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private Expression<Func<CancellationCharges, bool>> expression;
        private BaseSpecification<CancellationCharges> specification;

        private const string AlreadyExistsStr = "Cancellation Charges  already exists";
        private const string DoesNotExistStr = "Cancellation Charges does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public CancellationChargesService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New CancellationCharges {@model}", model);
            CancellationChargesResponse? cancellationChargesResponse = null;
            CancellationCharges cancellationCharges = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var cancellationChargesRequest = (CancellationChargesRequest)model;
            specification = new BaseSpecification<CancellationCharges>(expression);
            var existingDevice = await _repositoryFactory.GetRepository<CancellationCharges>().Find(specification).Where(x => x.Id == cancellationChargesRequest.id).CountAsync();
            if (existingDevice == 0)
            {
                cancellationCharges = _mapper.Map<CancellationChargesRequest, CancellationCharges>(cancellationChargesRequest);
                await _repositoryFactory.GetRepository<CancellationCharges>().AddAsync(cancellationCharges);

                cancellationChargesResponse = _mapper.Map<CancellationCharges, CancellationChargesResponse>(cancellationCharges);
                Log.Information("CancellationCharges Created of  {@cancellationChargesResponse}", cancellationChargesResponse);

            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(cancellationChargesResponse, message),
                Entity = cancellationCharges,
                EntityResponse = cancellationChargesResponse
            };
            return entityResponseModel;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete CancellationCharges with id {@id}", id);

            CancellationChargesResponse cancellationChargesResponse = new();
            CancellationCharges cancellationCharges = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<CancellationCharges>(expression);
            var existingDevice = _repositoryFactory.GetRepository<CancellationCharges>().Find(specification).Where(x => x.Id == id).ToList();
            if (existingDevice.IsNullOrAny())
            {
                cancellationCharges = existingDevice.FirstOrDefault();
                cancellationCharges.IsDeleted = true;
                await _repositoryFactory.GetRepository<CancellationCharges>().UpdateAsync(cancellationCharges);

                cancellationChargesResponse = _mapper.Map<CancellationCharges, CancellationChargesResponse>(cancellationCharges);
                Log.Information("Deleted CancellationCharges Responses {@cancellationChargesResponse}", cancellationChargesResponse);

            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<CancellationChargesResponse> cancellationChargesResponse = new();
            List<CancellationCharges> cancellationCharges = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new CancellationCharges(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<CancellationCharges>().CountAsync(expression);
            Log.Information("CancellationCharges Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                cancellationCharges = _repositoryFactory.GetRepository<CancellationCharges>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (cancellationCharges != null)
                {
                    cancellationChargesResponse = _mapper.Map<List<CancellationCharges>, List<CancellationChargesResponse>>(cancellationCharges);
                    Log.Information(" CancellationCharges Created of {@cancellationChargesResponse}", cancellationChargesResponse);
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(cancellationChargesResponse, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = cancellationCharges,
                EntityResponse = cancellationChargesResponse
            };
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update CancellationCharges {@model}", model);

            CancellationChargesResponse cancellationChargesResponse = null;
            CancellationCharges cancellationCharges = null;
            var message = string.Empty;
            expression = v => v.IsDeleted != true;
            CancellationChargesRequest cancellationChargesRequest = (CancellationChargesRequest)model;
            specification = new BaseSpecification<CancellationCharges>(expression);
            var existingDetail = _repositoryFactory.GetRepository<CancellationCharges>().Find(specification).Where(x => x.Id == cancellationChargesRequest.id).ToList();
            if (existingDetail.IsNullOrAny())
            {
                cancellationCharges = existingDetail.FirstOrDefault();
                _mapper.Map(cancellationChargesRequest, cancellationCharges);
                if (await _repositoryFactory.GetRepository<CancellationCharges>().UpdateAsync(cancellationCharges))
                {

                    cancellationChargesResponse = _mapper.Map<CancellationCharges, CancellationChargesResponse>(cancellationCharges);

                    Log.Information("Updated CancellationCharges Responses {@cancellationChargesResponse}", cancellationChargesResponse);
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
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(cancellationChargesResponse, message),
                Entity = cancellationCharges,
                EntityResponse = cancellationChargesResponse
            };
        }

        #region Private Methods
        private ISpecification<CancellationCharges> GetSpecification(Expression<Func<CancellationCharges, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<CancellationCharges>(expression);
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
