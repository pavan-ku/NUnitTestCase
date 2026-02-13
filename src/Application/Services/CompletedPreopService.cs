using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.CompletedPreOp;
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
    public class CompletedPreopService : ICompletedPreopService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private Expression<Func<CompletedPreOp, bool>> expression;
        private BaseSpecification<CompletedPreOp> specification;

        private const string AlreadyExistsStr = "CompletedPreOp already exists";
        private const string DoesNotExistStr = "CompletedPreOp does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public CompletedPreopService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        private ISpecification<CompletedPreOp> GetSpecification(Expression<Func<CompletedPreOp, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<CompletedPreOp>(expression);
            specification.IncludeExp = p => p.Include(o => o.PreOpActivityInsurerCarePlan);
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

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update Comborbidity{@model}", model);
            CompletedPreopResponse Response = null;
            CompletedPreOp completedPreop = null;
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            CompletedPreOpRequest Request = (CompletedPreOpRequest)model;
            specification = new BaseSpecification<CompletedPreOp>(expression);
            var existingDevice = _repositoryFactory.GetRepository<CompletedPreOp>().Find(specification).Where(x => x.Id == Request.id).ToList();

            if (existingDevice.IsNullOrAny())
            {
                completedPreop = existingDevice.FirstOrDefault();
                completedPreop.PreopId = Request.PreopId;
                completedPreop.IsCompleted = Request.IsCompleted;
                if (await _repositoryFactory.GetRepository<CompletedPreOp>().UpdateAsync(completedPreop))
                {

                    Response = _mapper.Map<CompletedPreOp, CompletedPreopResponse>(completedPreop);
                    Log.Information("Updated Comborbidity response {@Response}", Response);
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
                Entity = completedPreop,
                EntityResponse = Response
            };
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create new CompletedPreOp {@model}", model);
            CompletedPreopResponse? Response = null;
            CompletedPreOp completedPreOp = null;
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var Request = (CompletedPreOpRequest)model;
            specification = new BaseSpecification<CompletedPreOp>(expression);
            var existingpreop = await _repositoryFactory.GetRepository<CompletedPreOp>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingpreop == 0)
            {
                completedPreOp = _mapper.Map<CompletedPreOpRequest, CompletedPreOp>(Request);
                await _repositoryFactory.GetRepository<CompletedPreOp>().AddAsync(completedPreOp);

                Response = _mapper.Map<CompletedPreOp, CompletedPreopResponse>(completedPreOp);
                Log.Information("CompletedPreOp create of {@Response}", Response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = completedPreOp,
                EntityResponse = Response
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<CompletedPreopResponse> Response = new();
            List<CompletedPreOp> completedPreOps = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new CompletedPreOp(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<CompletedPreOp>().CountAsync(expression);
            Log.Information("CompletedPreOp count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                completedPreOps = _repositoryFactory.GetRepository<CompletedPreOp>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (completedPreOps != null)
                {
                    Response = _mapper.Map<List<CompletedPreOp>, List<CompletedPreopResponse>>(completedPreOps);
                    Log.Information("List of CompletedPreOp Response {@Response}", Response);
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = completedPreOps,
                EntityResponse = Response
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete Comborbidity with id {@id}", id);
            CompletedPreopResponse Response = null;
            CompletedPreOp completedPreOp = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<CompletedPreOp>(expression);
            var existingService = _repositoryFactory.GetRepository<CompletedPreOp>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingService.IsNullOrAny())
            {
                completedPreOp = existingService.FirstOrDefault();
                completedPreOp.IsDeleted = true;
                await _repositoryFactory.GetRepository<CompletedPreOp>().UpdateAsync(completedPreOp);

                Response = _mapper.Map<CompletedPreOp, CompletedPreopResponse>(completedPreOp);
                Log.Information("Deleted Comborbidity Response {@Response}", Response);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }
    }
}
