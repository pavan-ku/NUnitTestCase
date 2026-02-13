using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.ControlParameter;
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
    public class ControlParameterService : IControlParameterService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private Expression<Func<ControlParameter, bool>> expression;
        private BaseSpecification<ControlParameter> specification;

        private const string AlreadyExistsStr = "Control Parameter  already exists";
        private const string DoesNotExistStr = "Control Parameter does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public ControlParameterService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        public async Task<EntityResponseModel> UpdateAsync(IAuditableRequest[] model)
        {
            Log.Information("Update ControlParameter{@model}", model);
            ControlParameterResponse controlParameterResponse = new();
            List<ControlParameterResponse> responseList = new List<ControlParameterResponse>();
            ControlParameter? controlParameter = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            foreach (var request in model)
            {
                ControlParameterRequest controlParameterRequest = (ControlParameterRequest)request;
                specification = new BaseSpecification<ControlParameter>(expression);
                var existingDevice = _repositoryFactory.GetRepository<ControlParameter>().Find(specification).Where(x => x.Id == controlParameterRequest.id).ToList();

                if (existingDevice.IsNullOrAny())
                {
                    controlParameter = existingDevice.FirstOrDefault();
                    _mapper.Map(controlParameterRequest, controlParameter);
                    if (await _repositoryFactory.GetRepository<ControlParameter>().UpdateAsync(controlParameter))
                    {
                        controlParameterResponse = _mapper.Map<ControlParameter
                            , ControlParameterResponse>(controlParameter);
                        Log.Information("Updated Control Parameter response  {@controlParameterResponse}", controlParameterResponse);
                        responseList.Add(controlParameterResponse);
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
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(responseList, message),
                Entity = controlParameter,
                EntityResponse = controlParameterResponse
            };
        }

        public async Task<EntityResponseModel> CreateAsync(IAuditableRequest[] model)
        {
            Log.Information("Create New ControlParameter{@model}", model);

            ControlParameterResponse? controlParameterResponse = new();
            List<ControlParameterResponse> responses = new List<ControlParameterResponse>();
            ControlParameter? controlParameter = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            foreach (var request in model)
            {
                var controlParameterRequest = (ControlParameterRequest)request;
                specification = new BaseSpecification<ControlParameter>(expression);
                var existingDevice = await _repositoryFactory.GetRepository<ControlParameter>().Find(specification).Where(x => x.Id == controlParameterRequest.id).CountAsync();
                if (existingDevice == 0)
                {
                    controlParameter = _mapper.Map<ControlParameterRequest, ControlParameter>(controlParameterRequest);
                    await _repositoryFactory.GetRepository<ControlParameter>().AddAsync(controlParameter);

                    controlParameterResponse = _mapper.Map<ControlParameter, ControlParameterResponse>(controlParameter);
                    Log.Information("  Control Parameter Created of {@controlParameterResponse}", controlParameterResponse);
                    responses.Add(controlParameterResponse);
                }

                else
                {
                    message = AlreadyExistsStr;
                }
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(responses, message),
                Entity = controlParameter,
                EntityResponse = controlParameterResponse
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<ControlParameterResponse> controlParameterResponses = new();
            List<ControlParameter> controlParameters = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new ControlParameter(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<ControlParameter>().CountAsync(expression);
            Log.Information(" Control Parameter Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                controlParameters = _repositoryFactory.GetRepository<ControlParameter>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (controlParameters != null)
                {
                    controlParameterResponses = _mapper.Map<List<ControlParameter>, List<ControlParameterResponse>>(controlParameters);
                    Log.Information("List of Control Parameter Responses{@controlParameterResponses}", controlParameterResponses);
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(controlParameterResponses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = controlParameters,
                EntityResponse = controlParameterResponses
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete ControlParameter with id {@id}", id);
            ControlParameterResponse? controlParameterResponse = new();
            ControlParameter? controlParameter = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<ControlParameter>(expression);
            var existingDevice = _repositoryFactory.GetRepository<ControlParameter>().Find(specification).Where(x => x.Id == id).ToList();
            if (existingDevice.IsNullOrAny())
            {
                controlParameter = existingDevice.FirstOrDefault();
                controlParameter.IsDeleted = true;
                await _repositoryFactory.GetRepository<ControlParameter>().UpdateAsync(controlParameter);

                controlParameterResponse = _mapper.Map<ControlParameter, ControlParameterResponse>(controlParameter);
                Log.Information("Deleted ControlParameter Response{@controlParameterResponse}", controlParameterResponse);
            }
            else
            {
                message = DoesNotExistStr;
            }


            return true;
        }
        #region Private Methods
        private ISpecification<ControlParameter> GetSpecification(Expression<Func<ControlParameter, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<ControlParameter>(expression);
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

        public Task<EntityResponseModel> UpdateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }

        public Task<EntityResponseModel> CreateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }
        #endregion
    }
}
