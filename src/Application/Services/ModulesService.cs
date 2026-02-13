using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.Modules;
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
    public class ModulesService : IModulesService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<Modules> specification;
        private Expression<Func<Modules, bool>> expression;
        private const string AlreadyExistsStr = "QuestionnairePattern already exists";
        private const string DoesNotExistStr = "QuestionnairePattern does not exist";

        private Tenant tenant;
        private int pageSize = 10;
        private int pageNumber = 0;
        public ModulesService(IRepositoryFactory repositoryFactory,
             IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }
        private ISpecification<Modules> GetSpecification(Expression<Func<Modules, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<Modules>(expression);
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
            Log.Information("Create new Module{@model}", model);
            ModulesResponse? Response = new();
            Modules? modules = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var Request = (ModulesRequest)model;
            specification = new BaseSpecification<Modules>(expression);
            var existingsModules = await _repositoryFactory.GetRepository<Modules>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingsModules == 0)
            {
                modules = _mapper.Map<ModulesRequest, Modules>(Request);
                await _repositoryFactory.GetRepository<Modules>().AddAsync(modules);

                Response = _mapper.Map<Modules, ModulesResponse>(modules);
                Log.Information(" Module Created of {@Response}", Response);

            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = modules,
                EntityResponse = Response
            };
            return entityResponseModel;
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<ModulesResponse> Response = new();
            List<Modules> modules = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new Modules(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<Modules>().CountAsync(expression);
            Log.Information("Modules count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                modules = _repositoryFactory.GetRepository<Modules>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (modules != null)
                {
                    Response = _mapper.Map<List<Modules>, List<ModulesResponse>>(modules);
                    Log.Information("List of Modules Response {@Response}", Response);
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = modules,
                EntityResponse = Response
            };
        }

        public Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }
    }
}
