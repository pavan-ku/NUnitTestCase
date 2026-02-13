using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.MedicalService;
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
    public class MedicalService : IMedicalService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<MedicalServiceEntity> specification;
        private Expression<Func<MedicalServiceEntity, bool>> expression;
        private const string AlreadyExistsStr = "Medical service already exists";
        private const string DoesNotExistStr = "Medical service does not exist";


        private int pageSize = 10;
        private int pageNumber = 0;

        public MedicalService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        private ISpecification<MedicalServiceEntity> GetSpecification(Expression<Func<MedicalServiceEntity, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<MedicalServiceEntity>(expression);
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

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New Medical {@model}", model);
            MedicalServiceResponse? Response = new();
            MedicalServiceEntity? services = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var Request = (MedicalServiceRequest)model;
            specification = new BaseSpecification<MedicalServiceEntity>(expression);
            var existingDetails = await _repositoryFactory.GetRepository<MedicalServiceEntity>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
            if (existingDetails == 0)
            {
                services = _mapper.Map<MedicalServiceRequest, MedicalServiceEntity>(Request);
                await _repositoryFactory.GetRepository<MedicalServiceEntity>().AddAsync(services);

                Response = _mapper.Map<MedicalServiceEntity, MedicalServiceResponse>(services);
                Log.Information(" Medical Created of  {@Response}", Response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = services,
                EntityResponse = Response
            };
            return entityResponseModel;
        }
        #region NotImplemented
        public Task<bool> DeleteAsync(int id)
        {
            //MedicalServiceResponse Response = null;
            //MedicalServices services = new();
            //var message = string.Empty;
            //var existingService = (List<MedicalServices>)(await GetAsync(GetFilterCondition(idStr, id.ToString()))).Entity;

            //if (existingService.IsNullOrAny())
            //{
            //    services = existingService.FirstOrDefault();
            //    services.IsDeleted = true;
            //await _repositoryFactory.GetRepository<MedicalServiceEntity>().UpdateAsync(services);
            //      
            //    Response = _mapper.Map<MedicalServices, MedicalServiceResponse>(services);

            //}
            //else
            //{
            //    message = deviceDoesNotExistStr;
            //}

            throw new NotImplementedException();
            //return true;
        }
        #endregion
        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<MedicalServiceResponse> Response = new();
            List<MedicalServiceEntity> services = new();
            expression = v => v.IsDeleted != true;

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new MedicalServiceEntity(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<MedicalServiceEntity>().CountAsync(expression);
            Log.Information(" Medical count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                services = _repositoryFactory.GetRepository<MedicalServiceEntity>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (services != null)
                {
                    Response = _mapper.Map<List<MedicalServiceEntity>, List<MedicalServiceResponse>>(services);
                    Log.Information("List of Medical Response {@Response}", Response);
                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = services,
                EntityResponse = Response
            };
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update Medical {@model}", model);

            MedicalServiceResponse? Response = new();
            MedicalServiceEntity? services = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            MedicalServiceRequest Request = (MedicalServiceRequest)model;
            specification = new BaseSpecification<MedicalServiceEntity>(expression);
            var existingDetails = _repositoryFactory.GetRepository<MedicalServiceEntity>().Find(specification).Where(x => x.Id == Request.id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                services = existingDetails?.FirstOrDefault();
                services.ServiceName = Request.ServiceName;
                services.ShortLabel = Request.ShortLabel;
                services.Description = Request.Description;
                services.Tier1 = Request.Tier1;
                services.TierStandardPrice1 = Request.TierStandardPrice1;
                services.TierDiscountPrice1 = Request.TierDiscountPrice1;
                services.Tier2 = Request.Tier2;
                services.TierDiscountPrice2 = Request.TierDiscountPrice2;
                services.TierStandardPrice2 = Request.TierStandardPrice2;
                services.Tier3 = Request.Tier3;
                services.TierStandardPrice3 = Request.TierStandardPrice3;
                services.TierDiscountPrice3 = Request.TierDiscountPrice3;
                if (await _repositoryFactory.GetRepository<MedicalServiceEntity>().UpdateAsync(services))
                {

                    Response = _mapper.Map<MedicalServiceEntity, MedicalServiceResponse>(services);
                    Log.Information("Updated Medical Response {@Response}", Response);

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
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(services, message),
                Entity = services,
                EntityResponse = Response
            };
        }
    }
}
