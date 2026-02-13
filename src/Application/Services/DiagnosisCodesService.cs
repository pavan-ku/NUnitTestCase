using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.Diagnosis;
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
    public class DiagnosisCodesService : IDiagnosisCodeService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private Expression<Func<DiagnosisCodes, bool>> expression;
        private BaseSpecification<DiagnosisCodes> specification;

        private const string AlreadyExistsStr = "DiagnosisCodes already exists";
        private const string DoesNotExistStr = "DiagnosisCodes does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public DiagnosisCodesService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update current DiagnosisCodes{@model}", model);
            DiagnosisCodeResponse daignosiscodeResponse = new();
            DiagnosisCodes diagnosiscode = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            DiagnosisCodeRequest diagnosisCodesRequest = (DiagnosisCodeRequest)model;
            specification = new BaseSpecification<DiagnosisCodes>(expression);
            var existingDevice = _repositoryFactory.GetRepository<DiagnosisCodes>().Find(specification).Where(x => x.Id == diagnosisCodesRequest.id).ToList();

            if (existingDevice.IsNullOrAny())
            {
                diagnosiscode = existingDevice.FirstOrDefault();

                diagnosiscode.Code = diagnosisCodesRequest.Code;
                await _repositoryFactory.GetRepository<DiagnosisCodes>().UpdateAsync(diagnosiscode);

                daignosiscodeResponse = _mapper.Map<DiagnosisCodes, DiagnosisCodeResponse>(diagnosiscode);
                Log.Information(" Updated DiagnosisCodes Response {@daignosiscodeResponse}", daignosiscodeResponse);
            }
            else
            {
                message = DoesNotExistStr;
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(daignosiscodeResponse, message),
                Entity = diagnosiscode,
                EntityResponse = daignosiscodeResponse
            };
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New DiagnosisCodes{@model}", model);

            DiagnosisCodeResponse? diagnosisResponse = new();
            DiagnosisCodes diagnosiscodes = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var diagnosisCodesRequest = (DiagnosisCodeRequest)model;
            specification = new BaseSpecification<DiagnosisCodes>(expression);
            var existingDevice = await _repositoryFactory.GetRepository<DiagnosisCodes>().Find(specification).Where(x => x.Id == diagnosisCodesRequest.id).CountAsync();
            if (existingDevice == 0)
            {
                diagnosiscodes = _mapper.Map<DiagnosisCodeRequest, DiagnosisCodes>(diagnosisCodesRequest);
                await _repositoryFactory.GetRepository<DiagnosisCodes>().AddAsync(diagnosiscodes);

                diagnosisResponse = _mapper.Map<DiagnosisCodes, DiagnosisCodeResponse>(diagnosiscodes);
                Log.Information("DiagnosisCodes Created of {@diagnosisResponse}", diagnosisResponse);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(diagnosisResponse, message),
                Entity = diagnosiscodes,
                EntityResponse = diagnosisResponse
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel> GetAsync(FilterCondition? filterCondition = null)
        {
            List<DiagnosisCodeResponse> diagnosiscodeResponse = new();
            List<DiagnosisCodes> diagnosiscode = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new DiagnosisCodes(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<DiagnosisCodes>().CountAsync(expression);
            Log.Information(" DiagnosisCodes Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                diagnosiscode = _repositoryFactory.GetRepository<DiagnosisCodes>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (diagnosiscode != null)
                {
                    diagnosiscodeResponse = _mapper.Map<List<DiagnosisCodes>, List<DiagnosisCodeResponse>>(diagnosiscode);
                    Log.Information("List of DiagnosisCodes Response {@diagnosiscodeResponse}", diagnosiscodeResponse);
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(diagnosiscodeResponse, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = diagnosiscode,
                EntityResponse = diagnosiscodeResponse
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete DiagnosisCodes with id {@id}", id);
            DiagnosisCodeResponse diagnosiscodeResponse = new();
            DiagnosisCodes diagnosiscode = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<DiagnosisCodes>(expression);
            var existingDevice = _repositoryFactory.GetRepository<DiagnosisCodes>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingDevice.IsNullOrAny())
            {
                diagnosiscode = existingDevice.FirstOrDefault();
                diagnosiscode.IsDeleted = true;
                if (await _repositoryFactory.GetRepository<DiagnosisCodes>().UpdateAsync(diagnosiscode))
                {

                    diagnosiscodeResponse = _mapper.Map<DiagnosisCodes, DiagnosisCodeResponse>(diagnosiscode);
                    Log.Information("Deleted DiagnosisCodes Response {@diagnosiscodeResponse}", diagnosiscodeResponse);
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
            return true;
        }
        #region Private Methods
        private ISpecification<DiagnosisCodes> GetSpecification(Expression<Func<DiagnosisCodes, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<DiagnosisCodes>(expression);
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
        #endregion
    }
}
