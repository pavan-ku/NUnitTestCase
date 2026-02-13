using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.BankDetails;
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
    public class BankDetailsService : IBankDetailsService
    {

        #region Private Readonly
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private Expression<Func<BankDetail, bool>> expression;
        private BaseSpecification<BankDetail> specification;

        #endregion
        #region Consts
        private const string AlreadyExistsStr = "Bank Details already exists";
        private const string DoesNotExistStr = "Bank Details does not exist";



        #region Private Variables
        private int pageSize = 10;
        private int pageNumber = 0;
        #endregion

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="unitOfWork"></param>
        /// <param name="mapper"></param>
        public BankDetailsService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
        }

        private ISpecification<BankDetail> GetSpecification(Expression<Func<BankDetail, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<BankDetail>(expression);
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
            Log.Information("Create New BankDetail {@model}", model);
            BankDetailsResponse? bankDetailsResponse = null;
            BankDetail? bankDetails = null;
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            BankDetailsRequest bankDetailsRequest = (BankDetailsRequest)model;
            specification = new BaseSpecification<BankDetail>(expression);
            var existingDetail = await _repositoryFactory.GetRepository<BankDetail>().Find(specification).Where(x => x.Id == bankDetailsRequest.id).CountAsync();

            if (existingDetail == 0)
            {
                bankDetails = _mapper.Map<BankDetailsRequest, BankDetail>(bankDetailsRequest);
                await _repositoryFactory.GetRepository<BankDetail>().AddAsync(bankDetails);

                bankDetailsResponse = _mapper.Map<BankDetail, BankDetailsResponse>(bankDetails);

                Log.Information("BankDetail Created of  {@bankDetailsResponse}", bankDetailsResponse);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(bankDetailsResponse, message),
                Entity = bankDetails,
                EntityResponse = bankDetailsResponse
            };
            return entityResponseModel;
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<BankDetailsResponse> bankDetailsResponses = new();
            List<BankDetail> bankDetails = new();
            expression = v => v.IsDeleted != true;

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;
                expression = expression.GetExpressionFromProperties(new BankDetail(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<BankDetail>().CountAsync(expression);
            Log.Information("BankDetail Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize == 0 ? 1 : (count / (double)pageSize), MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                bankDetails = _repositoryFactory.GetRepository<BankDetail>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (bankDetails.IsNullOrAny())
                {

                    bankDetailsResponses = _mapper.Map<List<BankDetail>,
                        List<BankDetailsResponse>>(bankDetails);
                    Log.Information("List of BankDetail Responses {@bankDetailsResponses}", bankDetailsResponses);

                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(bankDetailsResponses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = bankDetails,
                EntityResponse = bankDetailsResponses
            };
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update current BankDetail {@model}", model);
            BankDetailsResponse bankDetailsResponse = null;
            BankDetail bankDetail = null;
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            BankDetailsRequest bankDetailsRequest = (BankDetailsRequest)model;
            specification = new BaseSpecification<BankDetail>(expression);
            var existingDetail = _repositoryFactory.GetRepository<BankDetail>().Find(specification).Where(x => x.Id == bankDetailsRequest.id).ToList();

            if (existingDetail.IsNullOrAny())
            {
                bankDetail = existingDetail.FirstOrDefault();
                _mapper.Map(bankDetailsRequest, bankDetail);
                if (await _repositoryFactory.GetRepository<BankDetail>().UpdateAsync(bankDetail))
                {

                    bankDetailsResponse = _mapper.Map<BankDetail, BankDetailsResponse>(bankDetail);
                    Log.Information("Updated BankDetail Responses {@bankDetailsResponse}", bankDetailsResponse);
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
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(bankDetailsResponse, message),
                Entity = bankDetail,
                EntityResponse = bankDetailsResponse
            };
            #endregion
        }
    }
}

