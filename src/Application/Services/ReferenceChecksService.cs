using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.ReferenceChecks;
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
    public class ReferenceChecksService : IReferenceChecksService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<ReferenceCheck> specification;
        Expression<Func<ReferenceCheck, bool>> expression;

        private const string AlreadyExistsStr = "ReferenceCheck already exists";
        private const string DoesNotExistStr = "ReferenceCheck does not exist";

        private int pageSize = 10;
        private int pageNumber = 1;

        public ReferenceChecksService(IRepositoryFactory repositoryFactory,
             IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }
        private ISpecification<ReferenceCheck> GetSpecification(Expression<Func<ReferenceCheck, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<ReferenceCheck>(expression);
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
            Log.Information("Creating new ReferenceCheck {@model}", model);
            ReferenceChecksResponse? Response = new();
            ReferenceCheck? reference = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var Request = (ReferenceChecksRequest)model;
            specification = new BaseSpecification<ReferenceCheck>(expression);
            var existingDetails = await _repositoryFactory.GetRepository<ReferenceCheck>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingDetails == 0)
            {
                reference = _mapper.Map<ReferenceChecksRequest, ReferenceCheck>(Request);
                await _repositoryFactory.GetRepository<ReferenceCheck>().AddAsync(reference);

                Response = _mapper.Map<ReferenceCheck, ReferenceChecksResponse>(reference);
                Log.Information("ReferenceCheck created of {@Response}", Response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = reference,
                EntityResponse = Response
            };
            return entityResponseModel;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete ReferenceCheck with id {@id}", id);
            ReferenceChecksResponse? Response = new();
            ReferenceCheck? reference = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<ReferenceCheck>(expression);
            var existingDetails = _repositoryFactory.GetRepository<ReferenceCheck>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                reference = existingDetails?.FirstOrDefault();
                reference.IsDeleted = true;
                await _repositoryFactory.GetRepository<ReferenceCheck>().UpdateAsync(reference);

                Response = _mapper.Map<ReferenceCheck, ReferenceChecksResponse>(reference);
                Log.Information("{@Response} ReferenceCheck Response deleted {@Response}", Response);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<ReferenceChecksResponse> Response = new();
            List<ReferenceCheck> references = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new ReferenceCheck(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<ReferenceCheck>().CountAsync(expression);
            Log.Information("ReferenceCheck count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                references = _repositoryFactory.GetRepository<ReferenceCheck>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                Log.Information("List of references in ReferenceCheck  {@references}", references.FirstOrDefault());


                if (references != null)
                {
                    Response = _mapper.Map<List<ReferenceCheck>, List<ReferenceChecksResponse>>(references);
                    Log.Information("List of ReferenceCheck Response {@Response}", Response.FirstOrDefault());
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = references,
                EntityResponse = Response
            };
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update ReferenceCheck {@model}", model);
            ReferenceChecksResponse? Response = new();
            ReferenceCheck? reference = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            ReferenceChecksRequest Request = (ReferenceChecksRequest)model;
            specification = new BaseSpecification<ReferenceCheck>(expression);
            var existingDetails = _repositoryFactory.GetRepository<ReferenceCheck>().Find(specification).Where(x => x.Id == Request.id).ToList();
            if (existingDetails.IsNullOrAny())
            {
                reference = existingDetails?.FirstOrDefault();
                _mapper.Map(Request, reference);
                if (await _repositoryFactory.GetRepository<ReferenceCheck>().UpdateAsync(reference))
                {
                    Response = _mapper.Map<ReferenceCheck, ReferenceChecksResponse>(reference);
                    Log.Information("{@Response} ReferenceCheck response updated ", Response);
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
                Entity = reference,
                EntityResponse = Response
            };
        }
    }
}
