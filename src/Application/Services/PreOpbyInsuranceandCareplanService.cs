using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.PreOpbyInsuranceandCareplan;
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
    public class PreOpbyInsuranceandCareplanService : IPreOpbyInsuranceandCareplanService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private BaseSpecification<PreOpbyInsuranceandCareplan> specification;
        private Expression<Func<PreOpbyInsuranceandCareplan, bool>> expression;
        private const string AlreadyExistsStr = "Pre-Op already exists";
        private const string DoesNotExistStr = "Pre-Op does not exist";

        private Tenant tenant;
        private int pageSize = 10;
        private int pageNumber = 0;

        public PreOpbyInsuranceandCareplanService(IRepositoryFactory repositoryFactory,
            IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;

            tenant = new Tenant();
            _httpContextAccessor = httpContextAccessor;

        }

        private ISpecification<PreOpbyInsuranceandCareplan> GetSpecification(Expression<Func<PreOpbyInsuranceandCareplan, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<PreOpbyInsuranceandCareplan>(expression);
            specification.IncludeExp = p => p.Include(o => o.CarePlan).Include(a => a.VOB);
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
            Log.Information("Create new PreOp by Insurance and Careplan {@model}", model);
            PreOpbyInsuranceandCareplanResponse? Response = new();
            expression = v => v.IsDeleted != true;
            PreOpbyInsuranceandCareplan preOpbyInsuranceandCareplan = new();
            specification = new BaseSpecification<PreOpbyInsuranceandCareplan>(expression);
            var message = string.Empty;
            var Request = (PreOpbyInsuranceandCareplanRequest)model;
            var existingDetails = await _repositoryFactory.GetRepository<PreOpbyInsuranceandCareplan>().Find(specification).Where(x =>
                   (x.UserId == Request.UserId) && (x.MandatedBy == Request.MandatedBy) && (x.PreOPActivitiesName == Request.PreOPActivitiesName) &&
                     (x.IsActive == true)).CountAsync();
            if (existingDetails == 0)
            {
                preOpbyInsuranceandCareplan = _mapper.Map<PreOpbyInsuranceandCareplanRequest, PreOpbyInsuranceandCareplan>(Request);
                preOpbyInsuranceandCareplan.IsActive = true;
                await _repositoryFactory.GetRepository<PreOpbyInsuranceandCareplan>().AddAsync(preOpbyInsuranceandCareplan);
                Response = _mapper.Map<PreOpbyInsuranceandCareplan, PreOpbyInsuranceandCareplanResponse>(preOpbyInsuranceandCareplan);
                Log.Information("PreOp by Insurance and Careplan Created of {@Response}", Response);
            }
            else
            {
                message = AlreadyExistsStr;
            }
            //var Request = (PreOpbyInsuranceandCareplanRequest)model;
            //var existingDetails = _repositoryFactory.GetRepository<PreOpbyInsuranceandCareplan>().Find(specification).Where(x => x.Id == Request.id).ToList();
            //if (!existingDetails.IsNullOrAny())
            //{
            //    services = _mapper.Map<PreOpbyInsuranceandCareplanRequest, PreOpbyInsuranceandCareplan>(Request);
            //    await _repositoryFactory.GetRepository<PreOpbyInsuranceandCareplan>().AddAsync(services);

            //    Response = _mapper.Map<PreOpbyInsuranceandCareplan, PreOpbyInsuranceandCareplanResponse>(services);
            //     Log.Information("PreOp by Insurance and Careplan Created of {@Response}", Response);
            //}
            //else
            //{
            //    message = AlreadyExistsStr;
            //}

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = preOpbyInsuranceandCareplan,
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
            List<PreOpbyInsuranceandCareplanResponse> Response = new();
            expression = v => v.IsDeleted != true;
            List<PreOpbyInsuranceandCareplan> details = new();


            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new PreOpbyInsuranceandCareplan(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<PreOpbyInsuranceandCareplan>().CountAsync(expression);
            Log.Information(" PreOp by Insurance and Careplan Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                details = _repositoryFactory.GetRepository<PreOpbyInsuranceandCareplan>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (details != null)
                {
                    Response = _mapper.Map<List<PreOpbyInsuranceandCareplan>, List<PreOpbyInsuranceandCareplanResponse>>(details);
                    Log.Information("List of PreOp by Insurance and Careplan Response {@Response}", Response.FirstOrDefault());
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = details,
                EntityResponse = Response
            };
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update new PreOp by Insurance and Careplan {@model}", model);
            PreOpbyInsuranceandCareplanResponse? Response = new();
            expression = v => v.IsDeleted != true;
            PreOpbyInsuranceandCareplan? preOpbyInsuranceandCareplan = new();
            specification = new BaseSpecification<PreOpbyInsuranceandCareplan>(expression);
            var message = string.Empty;
            PreOpbyInsuranceandCareplanRequest Request = (PreOpbyInsuranceandCareplanRequest)model;

            var existingDetails = _repositoryFactory.GetRepository<PreOpbyInsuranceandCareplan>().Find(specification).Where(x => x.Id == Request.id).ToList();

            if (existingDetails != null)
            {
                preOpbyInsuranceandCareplan = existingDetails.FirstOrDefault();
                _mapper.Map(Request, preOpbyInsuranceandCareplan);
                preOpbyInsuranceandCareplan.CompletedDate = DateTime.UtcNow;
                if (await _repositoryFactory.GetRepository<PreOpbyInsuranceandCareplan>().UpdateAsync(preOpbyInsuranceandCareplan))
                {

                    Response = _mapper.Map<PreOpbyInsuranceandCareplan, PreOpbyInsuranceandCareplanResponse>(preOpbyInsuranceandCareplan);
                    Log.Information("Updated PreOp by Insurance and Careplan Response {@Response}", Response);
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
                Entity = preOpbyInsuranceandCareplan,
                EntityResponse = Response
            };
        }
    }
}
