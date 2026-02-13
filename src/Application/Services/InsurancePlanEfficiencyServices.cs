using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.InsurancePlanEfficiency;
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
    public class InsurancePlanEfficiencyServices : IInsurancePlanEfficiencyService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<InsurancePlanEfficiency> specification;
        private Expression<Func<InsurancePlanEfficiency, bool>> expression;

        private const string AlreadyExistsStr = "Insurance Plan Efficiency already exists";
        private const string DoesNotExistStr = "Insurance Plan Efficiency does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;
        public InsurancePlanEfficiencyServices(IRepositoryFactory repositoryFactory,
             IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create new Insurance Plan Efficiency {@model}", model);
            InsurancePlanEfficiencyResponse? Response = new();
            InsurancePlanEfficiency insurancePlanEfficiency = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var Request = (InsurancePlanEfficiencyRequest)model;
            specification = new BaseSpecification<InsurancePlanEfficiency>(expression);
            var existingInsurancePlan = await _repositoryFactory.GetRepository<InsurancePlanEfficiency>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingInsurancePlan == 0)
            {
                insurancePlanEfficiency = _mapper.Map<InsurancePlanEfficiencyRequest, InsurancePlanEfficiency>(Request);
                await _repositoryFactory.GetRepository<InsurancePlanEfficiency>().AddAsync(insurancePlanEfficiency);

                Response = _mapper.Map<InsurancePlanEfficiency, InsurancePlanEfficiencyResponse>(insurancePlanEfficiency);
                Log.Information(" Insurance Plan Efficiency Created of  {@Response}", Response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = insurancePlanEfficiency,
                EntityResponse = Response
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition)
        {
            List<InsurancePlanEfficiencyResponse> insurancePlanEfficiencyResponse = new();
            List<InsurancePlanEfficiency> insurancePlanEfficiency = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new InsurancePlanEfficiency(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<InsurancePlanEfficiency>().CountAsync(expression);
            Log.Information("Insurance Plan Efficiency Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                insurancePlanEfficiency = _repositoryFactory.GetRepository<InsurancePlanEfficiency>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (insurancePlanEfficiency != null)
                {
                    insurancePlanEfficiencyResponse = _mapper.Map<List<InsurancePlanEfficiency>, List<InsurancePlanEfficiencyResponse>>(insurancePlanEfficiency);
                    Log.Information("List of Insurance Plan Efficiency Response {@insurancePlanEfficiencyResponse}", insurancePlanEfficiencyResponse);

                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(insurancePlanEfficiencyResponse, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = insurancePlanEfficiency,
                EntityResponse = insurancePlanEfficiencyResponse
            };
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update Insurance Plan Efficiency {@model}", model);
            InsurancePlanEfficiencyResponse? Response = new();
            InsurancePlanEfficiency? insurancePlanEfficiency = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            InsurancePlanEfficiencyRequest Request = (InsurancePlanEfficiencyRequest)model;
            specification = new BaseSpecification<InsurancePlanEfficiency>(expression);
            var existingInsurancePlan = _repositoryFactory.GetRepository<InsurancePlanEfficiency>().Find(specification).Where(x => x.Id == Request.id).ToList();
            if (existingInsurancePlan.IsNullOrAny())
            {
                insurancePlanEfficiency = existingInsurancePlan?.FirstOrDefault();
                _mapper.Map(Request, insurancePlanEfficiency);
                if (await _repositoryFactory.GetRepository<InsurancePlanEfficiency>().UpdateAsync(insurancePlanEfficiency))
                {
                    Response = _mapper.Map<InsurancePlanEfficiency, InsurancePlanEfficiencyResponse>(insurancePlanEfficiency);
                    Log.Information("Updated Insurance Plan Efficiency Response {@Response}", Response);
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
                Entity = insurancePlanEfficiency,
                EntityResponse = Response
            };
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        private ISpecification<InsurancePlanEfficiency> GetSpecification(Expression<Func<InsurancePlanEfficiency, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<InsurancePlanEfficiency>(expression);
            specification.IncludeExp = p => p.Include(o => o.InsuranceBasicDetail);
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
    }
}
