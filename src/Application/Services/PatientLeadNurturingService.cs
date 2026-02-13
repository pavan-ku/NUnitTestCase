using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.PatientLeadNurturing;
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
    public class PatientLeadNurturingService : IPatientLeadNurturingService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private Expression<Func<PatientLeadNurturing, bool>> expression;
        private BaseSpecification<PatientLeadNurturing> specification;
        private const string AlreadyExistsStr = "LeadNurturing already exists";
        private const string DoesNotExistStr = "LeadNurturing does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public PatientLeadNurturingService(IRepositoryFactory repositoryFactory,
            IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;

            _httpContextAccessor = httpContextAccessor;

        }

        public async Task<EntityResponseModel> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update LeadNurturing {@model}", model);
            PatientLeadNurturingResponse response = null;
            expression = v => v.IsDeleted != true;
            PatientLeadNurturing leadNurturing = null;
            specification = new BaseSpecification<PatientLeadNurturing>(expression);
            var message = string.Empty;
            PatientLeadNurturingRequest request = (PatientLeadNurturingRequest)model;

            var existingDevice = _repositoryFactory.GetRepository<PatientLeadNurturing>().Find(specification).Where(x => x.Id == request.id).ToList();

            if (existingDevice.IsNullOrAny())
            {
                leadNurturing = existingDevice.FirstOrDefault();
                _mapper.Map(request, leadNurturing);
                if (await _repositoryFactory.GetRepository<PatientLeadNurturing>().UpdateAsync(leadNurturing))
                {

                    response = _mapper.Map<PatientLeadNurturing, PatientLeadNurturingResponse>(leadNurturing);
                    Log.Information(" Updated LeadNurturing Response {@response}", response);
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
                Entity = leadNurturing,
                EntityResponse = response
            };
        }

        public async Task<EntityResponseModel> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New LeadNurnturing {@model}", model);

            PatientLeadNurturingResponse? response = null;
            expression = v => v.IsDeleted != true;
            PatientLeadNurturing leadNurturing = null;
            specification = new BaseSpecification<PatientLeadNurturing>(expression);
            var message = string.Empty;
            var request = (PatientLeadNurturingRequest)model;
            var existingDevice = await _repositoryFactory.GetRepository<PatientLeadNurturing>().Find(specification).Where(x => x.Id == request.id).CountAsync();
            if (existingDevice == 0)
            {
                leadNurturing = _mapper.Map<PatientLeadNurturingRequest, PatientLeadNurturing>(request);
                await _repositoryFactory.GetRepository<PatientLeadNurturing>().AddAsync(leadNurturing);

                response = _mapper.Map<PatientLeadNurturing, PatientLeadNurturingResponse>(leadNurturing);
                Log.Information("LeadNurnturing Created of {@response}", response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(response, message),
                Entity = leadNurturing,
                EntityResponse = response
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel> GetAsync(FilterCondition? filterCondition = null)
        {
            List<PatientLeadNurturingResponse> responses = new();
            expression = v => v.IsDeleted != true;
            List<PatientLeadNurturing> leadNurturings = new();

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new PatientLeadNurturing(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<PatientLeadNurturing>().CountAsync(expression);
            Log.Information("Lead Nurturing Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                leadNurturings = _repositoryFactory.GetRepository<PatientLeadNurturing>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                Log.Information("List of Lead Nurturing Entity {@leadNurturings}", leadNurturings);

                if (leadNurturings != null)
                {
                    responses = _mapper.Map<List<PatientLeadNurturing>, List<PatientLeadNurturingResponse>>(leadNurturings);
                    Log.Information("List of Lead Nurturing responses {@responses}", responses);
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(responses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = leadNurturings,
                EntityResponse = responses
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete LeadNurturing with id {@id}", id);

            PatientLeadNurturingResponse response = null;
            expression = v => v.IsDeleted != true;
            PatientLeadNurturing leadNurturing = new();
            specification = new BaseSpecification<PatientLeadNurturing>(expression);
            var message = string.Empty;
            var existingDevice = _repositoryFactory.GetRepository<PatientLeadNurturing>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingDevice.IsNullOrAny())
            {
                leadNurturing = existingDevice.FirstOrDefault();
                leadNurturing.IsDeleted = true;
                await _repositoryFactory.GetRepository<PatientLeadNurturing>().UpdateAsync(leadNurturing);

                response = _mapper.Map<PatientLeadNurturing, PatientLeadNurturingResponse>(leadNurturing);
                Log.Information("Deleted LeadNurturing  Response {@response}", response);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }
        #region Private Methods
        private ISpecification<PatientLeadNurturing> GetSpecification(Expression<Func<PatientLeadNurturing, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<PatientLeadNurturing>(expression);
            //specification.IncludeExp = p => p.Include(o => o.Address);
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
