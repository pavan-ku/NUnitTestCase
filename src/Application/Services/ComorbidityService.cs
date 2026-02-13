using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.Comorbidity;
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
    public class ComorbidityService : IComorbidityService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private Expression<Func<Comorbidity, bool>> expression;
        private BaseSpecification<Comorbidity> specification;

        private const string AlreadyExistsStr = "Comborbidity already exists";
        private const string DoesNotExistStr = "Comboribidity does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public ComorbidityService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        private ISpecification<Comorbidity> GetSpecification(Expression<Func<Comorbidity, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<Comorbidity>(expression);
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
            Log.Information("Create new Comborbidity{@model}", model);
            ComorbidityResponse? Response = new();
            Comorbidity comorbidity = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var Request = (ComorbidityRequest)model;
            specification = new BaseSpecification<Comorbidity>(expression);
            var existingComorbidity = await _repositoryFactory.GetRepository<Comorbidity>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingComorbidity == 0)
            {
                comorbidity = _mapper.Map<ComorbidityRequest, Comorbidity>(Request);
                await _repositoryFactory.GetRepository<Comorbidity>().AddAsync(comorbidity);

                Response = _mapper.Map<Comorbidity, ComorbidityResponse>(comorbidity);
                Log.Information("Comborbidity created of {@Response}", Response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = comorbidity,
                EntityResponse = Response
            };
            return entityResponseModel;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete Comborbidity with id {@id}", id);
            ComorbidityResponse Response = null;
            Comorbidity comorbidity = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<Comorbidity>(expression);
            var existingService = _repositoryFactory.GetRepository<Comorbidity>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingService.IsNullOrAny())
            {
                comorbidity = existingService.FirstOrDefault();
                comorbidity.IsDeleted = true;
                await _repositoryFactory.GetRepository<Comorbidity>().UpdateAsync(comorbidity);

                Response = _mapper.Map<Comorbidity, ComorbidityResponse>(comorbidity);
                Log.Information("Deleted Comborbidity response  {@Response}", Response);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<ComorbidityResponse> Response = new();
            List<Comorbidity> comorbidities = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new Comorbidity(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<Comorbidity>().CountAsync(expression);
            Log.Information(" Comorbidity count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                comorbidities = _repositoryFactory.GetRepository<Comorbidity>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (comorbidities != null)
                {
                    Response = _mapper.Map<List<Comorbidity>, List<ComorbidityResponse>>(comorbidities);
                    Log.Information("List of Comorbidity Response {@Response}", Response);
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = comorbidities,
                EntityResponse = Response
            };
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update Comborbidity {@model}", model);
            ComorbidityResponse Response = new();
            Comorbidity comorbidity = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            ComorbidityRequest Request = (ComorbidityRequest)model;
            specification = new BaseSpecification<Comorbidity>(expression);
            var existingDevice = _repositoryFactory.GetRepository<Comorbidity>().Find(specification).Where(x => x.Id == Request.id).ToList();

            if (existingDevice.IsNullOrAny())
            {
                comorbidity = existingDevice.FirstOrDefault();
                comorbidity.Name = Request.name;
                if (await _repositoryFactory.GetRepository<Comorbidity>().UpdateAsync(comorbidity))
                {

                    Response = _mapper.Map<Comorbidity, ComorbidityResponse>(comorbidity);
                    Log.Information("Updated Comborbidity Response {@Response}", Response);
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
                Entity = comorbidity,
                EntityResponse = Response
            };
        }
    }
}
