using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.Stages;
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
    public class StagesService : IStagesService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<Stages> specification;
        private Expression<Func<Stages, bool>> expression;

        private const string AlreadyExistsStr = "Stage already exists";
        private const string DoesNotExistStr = "Stage does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;
        public StagesService(IRepositoryFactory repositoryFactory,
             IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        private ISpecification<Stages> GetSpecification(Expression<Func<Stages, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<Stages>(expression);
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
            Log.Information("Create new Stage {@model}", model);
            StageResponse? Response = new();
            Stages? stages = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var Request = (StageRequest)model;
            specification = new BaseSpecification<Stages>(expression);
            var existingDetails = await _repositoryFactory.GetRepository<Stages>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingDetails == 0)
            {
                stages = _mapper.Map<StageRequest, Stages>(Request);
                await _repositoryFactory.GetRepository<Stages>().AddAsync(stages);

                Response = _mapper.Map<Stages, StageResponse>(stages);
                Log.Information("Stage created {@Response}", Response);
            }
            else
            {
                message = AlreadyExistsStr;
            }
            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = stages,
                EntityResponse = Response
            };
            return entityResponseModel;
        }
        #region Not Needed
        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Deleting current Job{@id}", id);
            StageResponse Response = null;
            Stages stage = new();
            var message = string.Empty;
            var existingstages = _repositoryFactory.GetRepository<Stages>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingstages.IsNullOrAny())
            {
                stage = existingstages.FirstOrDefault();
                stage.IsDeleted = true;
                await _repositoryFactory.GetRepository<Stages>().UpdateAsync(stage);

                Response = _mapper.Map<Stages, StageResponse>(stage);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }
        #endregion
        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<StageResponse> Response = new();
            List<Stages> stages = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new Stages(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<Stages>().CountAsync(expression);
            Log.Information("Stages count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                stages = _repositoryFactory.GetRepository<Stages>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                Log.Information("List of Stages {@stages}", stages.FirstOrDefault());
                if (stages != null)
                {
                    Response = _mapper.Map<List<Stages>, List<StageResponse>>(stages);
                    Log.Information("List of Stages {@Response}", Response.FirstOrDefault());
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = stages,
                EntityResponse = Response
            };
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update current Stage {@model}", model);
            StageResponse? Response = new();
            Stages? stage = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            StageRequest Request = (StageRequest)model;
            specification = new BaseSpecification<Stages>(expression);
            var existingsstage = _repositoryFactory.GetRepository<Stages>().Find(specification).Where(x => x.Id == Request.id).ToList();
            if (existingsstage.IsNullOrAny())
            {

                stage = existingsstage?.FirstOrDefault();
                _mapper.Map(Request, stage);
                if (await _repositoryFactory.GetRepository<Stages>().UpdateAsync(stage))
                {
                    Response = _mapper.Map<Stages, StageResponse>(stage);
                    Log.Information("Updated Stages Response {@Response}", Response);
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
                Entity = stage,
                EntityResponse = Response
            };
        }
    }
}
