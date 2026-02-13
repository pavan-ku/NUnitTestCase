using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.CommunicationDetail;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.Helpers;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.Core.Entities;
using Naava.Infrastructure.Repository.Interfaces;
using Naava.Infrastructure.Specifications;
using Naava.Infrastructure.Specifications.Interfaces;

using Serilog;
using System.Data;
using System.Linq.Expressions;

namespace Naava.Application.Services
{
    public class CommunicationDetailsService : ICommunicationDetailsService
    {
        #region Private Readonly
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private Expression<Func<CommunicationDetail, bool>> expression;
        private BaseSpecification<CommunicationDetail> specification;

        #endregion
        #region Consts
        private const string AlreadyExistsStr = "CommunicationDetail already exists";
        private const string DoesNotExistStr = "CommunicationDetail does not exist";
        #endregion

        #region Private Variables
        private int pageSize = 10;
        private int pageNumber = 0;
        #endregion

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="unitOfWork"></param>
        /// <param name="mapper"></param>
        public CommunicationDetailsService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        #region Public Methods
        public async Task<EntityResponseModel> GetAsync(FilterCondition filterCondition = null)
        {
            List<CommunicationDetailResponse> communicationDetailResponses = new();
            List<CommunicationDetail> communicationDetails = new();
            expression = v => v.IsDeleted != true;

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;
                expression = expression.GetExpressionFromProperties(new CommunicationDetail(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<CommunicationDetail>().CountAsync(expression);
            Log.Information("Get the CommunicationDetail Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize == 0 ? 1 : (count / (double)pageSize), MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                communicationDetails = _repositoryFactory.GetRepository<CommunicationDetail>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (communicationDetails.IsNullOrAny())
                {

                    communicationDetailResponses = _mapper.Map<List<CommunicationDetail>,
                        List<CommunicationDetailResponse>>(communicationDetails);
                    Log.Information("Getting the CommunicationDetails Responses {@communicationDetailResponses}", communicationDetailResponses);

                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(communicationDetailResponses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = communicationDetails,
                EntityResponse = communicationDetailResponses
            };
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New CommunicationDetail{@model}", model);
            CommunicationDetailResponse? communicationDetailResponse = null;
            CommunicationDetail? communicationDetail = null;
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            CommunicationDetailRequest communicationDetailRequest = (CommunicationDetailRequest)model;
            specification = new BaseSpecification<CommunicationDetail>(expression);
            var existingDetail = await _repositoryFactory.GetRepository<CommunicationDetail>().Find(specification).Where(x => x.Id == communicationDetailRequest.id).CountAsync();
            if (existingDetail == 0)
            {
                communicationDetail = _mapper.Map<CommunicationDetailRequest, CommunicationDetail>(communicationDetailRequest);
                await _repositoryFactory.GetRepository<CommunicationDetail>().AddAsync(communicationDetail);

                communicationDetailResponse = _mapper.Map<CommunicationDetail, CommunicationDetailResponse>
                     (communicationDetail);
                Log.Information("Create New CommunicationDetail Response {@communicationDetailResponse}", communicationDetailResponse);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(communicationDetailResponse, message),
                Entity = communicationDetail,
                EntityResponse = communicationDetailResponse
            };
            return entityResponseModel;
        }
        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update current CommunicationDetail{@model}", model);

            CommunicationDetailResponse communicationDetailResponse = new();
            CommunicationDetail communicationDetail = new();
            var message = string.Empty;
            expression = v => v.IsDeleted != true;
            CommunicationDetailRequest communicationDetailRequest = (CommunicationDetailRequest)model;
            specification = new BaseSpecification<CommunicationDetail>(expression);
            var existingDetail = _repositoryFactory.GetRepository<CommunicationDetail>().Find(specification).Where(x => x.Id == communicationDetailRequest.id).ToList();

            if (existingDetail.IsNullOrAny())
            {
                communicationDetail = existingDetail.FirstOrDefault();
                _mapper.Map(communicationDetailRequest, communicationDetail);
                if (await _repositoryFactory.GetRepository<CommunicationDetail>().UpdateAsync(communicationDetail))
                {

                    communicationDetailResponse = _mapper.Map<CommunicationDetail, CommunicationDetailResponse>(communicationDetail);
                    Log.Information("Update current CommunicationDetail Responses {@communicationDetailResponse}", communicationDetailResponse);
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
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(communicationDetailResponse, message),
                Entity = communicationDetail,
                EntityResponse = communicationDetailResponse
            };
        }
        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete CommunicationDetail{@id}", id);
            CommunicationDetailResponse communicationDetailResponse = new();
            CommunicationDetail User = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<CommunicationDetail>(expression);
            var existingRole = _repositoryFactory.GetRepository<CommunicationDetail>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingRole.IsNullOrAny())
            {
                User = existingRole.FirstOrDefault();

                User.IsDeleted = true;
                await _repositoryFactory.GetRepository<CommunicationDetail>().UpdateAsync(User);

                communicationDetailResponse = _mapper.Map<CommunicationDetail, CommunicationDetailResponse>(User);
                Log.Information("Deleted CommunicationDetail To check the Response {@communicationDetailResponse}", communicationDetailResponse);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }
        #endregion

        #region Private Methods
        private ISpecification<CommunicationDetail> GetSpecification(Expression<Func<CommunicationDetail, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<CommunicationDetail>(expression);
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
