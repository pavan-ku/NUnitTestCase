using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.CPTCodes;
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
    public class CPTCodeService : ICPTCodeService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private Expression<Func<CPTCodes, bool>> expression;
        private BaseSpecification<CPTCodes> specification;
        private const string AlreadyExistsStr = "CPTCode already exists";
        private const string DoesNotExistStr = "CPTCode does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public CPTCodeService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update CPTCode {@model}", model);
            CPTCodeResponse cptcodeResponse = new();
            CPTCodes cptcode = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            CPTCodesRequest cPTCodesRequest = (CPTCodesRequest)model;
            specification = new BaseSpecification<CPTCodes>(expression);
            var existingDevice = _repositoryFactory.GetRepository<CPTCodes>().Find(specification).Where(x => x.Id == cPTCodesRequest.id).ToList();
            if (existingDevice.IsNullOrAny())
            {
                cptcode = existingDevice.FirstOrDefault();
                cptcode.Code = cPTCodesRequest.Code;
                if (await _repositoryFactory.GetRepository<CPTCodes>().UpdateAsync(cptcode))
                {
                    cptcodeResponse = _mapper.Map<CPTCodes, CPTCodeResponse>(cptcode);
                    Log.Information("Updated CPTCode Response {@cptcodeResponse}", cptcodeResponse);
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
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(cptcodeResponse, message),
                Entity = cptcode,
                EntityResponse = cptcodeResponse
            };
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New CPTCode{@model}", model);

            CPTCodeResponse? cptcodeResponse = new();
            CPTCodes cptcode = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var cPTCodesRequest = (CPTCodesRequest)model;
            specification = new BaseSpecification<CPTCodes>(expression);
            var existingDevice = await _repositoryFactory.GetRepository<CPTCodes>().Find(specification).Where(x => x.Code == cPTCodesRequest.Code).CountAsync();
            if (existingDevice == 0)
            {
                cptcode = _mapper.Map<CPTCodesRequest, CPTCodes>(cPTCodesRequest);
                await _repositoryFactory.GetRepository<CPTCodes>().AddAsync(cptcode);

                cptcodeResponse = _mapper.Map<CPTCodes, CPTCodeResponse>(cptcode);
                Log.Information(" CPTCode created of {@cptcodeResponse}", cptcodeResponse);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(cptcodeResponse, message),
                Entity = cptcode,
                EntityResponse = cptcodeResponse
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<CPTCodeResponse> cptcodeResponse = new();
            List<CPTCodes> cptcode = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new CPTCodes(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<CPTCodes>().CountAsync(expression);
            Log.Information("CPTCodes Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                cptcode = _repositoryFactory.GetRepository<CPTCodes>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (cptcode != null)
                {
                    cptcodeResponse = _mapper.Map<List<CPTCodes>, List<CPTCodeResponse>>(cptcode);
                    Log.Information("List of CPTCodes Response {@cptcodeResponse}", cptcodeResponse);
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(cptcodeResponse, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = cptcode,
                EntityResponse = cptcodeResponse
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete CPTCode with id {@id}", id);

            CPTCodeResponse cptcodeResponse = new();
            CPTCodes? cPTCodes = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<CPTCodes>(expression);
            var existingDevice = _repositoryFactory.GetRepository<CPTCodes>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingDevice.IsNullOrAny())
            {
                cPTCodes = existingDevice.FirstOrDefault();
                cPTCodes.IsDeleted = true;
                await _repositoryFactory.GetRepository<CPTCodes>().UpdateAsync(cPTCodes);

                cptcodeResponse = _mapper.Map<CPTCodes, CPTCodeResponse>(cPTCodes);
                Log.Information("Deleted CPTCode response {@cptcodeResponse}", cptcodeResponse);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }
        #region Private Methods
        private ISpecification<CPTCodes> GetSpecification(Expression<Func<CPTCodes, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<CPTCodes>(expression);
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
