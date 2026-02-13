using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.MakePayment;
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
    public class MakePaymentService : IMakePaymentService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<MakePayment> specification;

        private Expression<Func<MakePayment, bool>> expression;
        private const string AlreadyExistsStr = "MakePayment already exists";
        private const string DoesNotExistStr = "MakePayment does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public MakePaymentService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update SignDocuments {@model}", model);
            MakePaymentResponse? response = new();
            MakePayment? makePayment = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            MakePaymentRequest request = (MakePaymentRequest)model;
            specification = new BaseSpecification<MakePayment>(expression);
            var existingDetails = _repositoryFactory.GetRepository<MakePayment>().Find(specification).Where(x => x.Id == request.id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                makePayment = existingDetails?.FirstOrDefault();
                if (await _repositoryFactory.GetRepository<MakePayment>().UpdateAsync(makePayment))
                {
                    response = _mapper.Map<MakePayment, MakePaymentResponse>(makePayment);
                    Log.Information(" Updated Sign Documents Response{@response}", response);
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
                Entity = makePayment,
                EntityResponse = response
            };
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New MakePayment {@model}", model);

            MakePaymentResponse? response = new();
            MakePayment? makePayment = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var makePaymentRequest = (MakePaymentRequest)model;
            specification = new BaseSpecification<MakePayment>(expression);
            var existingDetails = await _repositoryFactory.GetRepository<MakePayment>().Find(specification).Where(x => x.Id == makePaymentRequest.id).CountAsync();
            if (existingDetails == 0)
            {
                makePayment = _mapper.Map<MakePaymentRequest, MakePayment>(makePaymentRequest);
                await _repositoryFactory.GetRepository<MakePayment>().AddAsync(makePayment);

                response = _mapper.Map<MakePayment, MakePaymentResponse>(makePayment);
                Log.Information("Created MakePayment of {@response}", response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(response, message),
                Entity = makePayment,
                EntityResponse = response
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<MakePaymentResponse> responses = new();
            List<MakePayment> makePayments = new();
            expression = v => v.IsDeleted != true;

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new MakePayment(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<MakePayment>().CountAsync(expression);
            Log.Information(" MakePayment Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                makePayments = _repositoryFactory.GetRepository<MakePayment>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (makePayments != null)
                {
                    responses = _mapper.Map<List<MakePayment>, List<MakePaymentResponse>>(makePayments);
                    Log.Information("List of Make Payment Response {@responses}", responses);
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(responses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = makePayments,
                EntityResponse = responses
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete MakePayment with id {@id}", id);

            MakePaymentResponse? response = new();
            MakePayment? makePayment = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<MakePayment>(expression);
            var existingDetails = _repositoryFactory.GetRepository<MakePayment>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                makePayment = existingDetails?.FirstOrDefault();
                makePayment.IsDeleted = true;
                await _repositoryFactory.GetRepository<MakePayment>().UpdateAsync(makePayment);

                response = _mapper.Map<MakePayment, MakePaymentResponse>(makePayment);
                Log.Information("Deleted MakePayment Response {@response}", response);

            }
            else
            {
                message = AlreadyExistsStr;
            }
            return true;
        }

        #region Private Methods
        private ISpecification<MakePayment> GetSpecification(Expression<Func<MakePayment, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<MakePayment>(expression);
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
