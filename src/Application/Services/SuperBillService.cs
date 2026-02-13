using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.SuperBill;
using Naava.Application.DTO.UserInfoForChat;
using Naava.Application.Helpers;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.Core.Entities;
using Naava.Core.Enums;
using Naava.Infrastructure.Repository.Interfaces;
using Naava.Infrastructure.Specifications;
using Naava.Infrastructure.Specifications.Interfaces;
using Serilog;
using System.Linq.Expressions;

namespace Naava.Application.Services
{
    public class SuperBillService : ISuperBillService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private BaseSpecification<SuperBill> specification;
        private Expression<Func<SuperBill, bool>> expression;
        private BaseSpecification<User> userSpecification;
        private Expression<Func<User, bool>> userExpression;

        private const string AlreadyExistsStr = "SuperBill already exists";
        private const string DoesNotExistStr = "SuperBill does not exist";
        private int pageSize = 10;
        private int pageNumber = 0;

        public SuperBillService(IRepositoryFactory repositoryFactory,
            IMapper mapper)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            expression = v => v.IsDeleted != true;
            specification = new BaseSpecification<SuperBill>(expression);
            userExpression = v => v.IsDeleted != true;
            userSpecification = new BaseSpecification<User>(userExpression);
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update SuperBill {@model}", model);

            SuperBillResponse? response = new();
            SuperBill? superBill = new();
            var message = string.Empty;
            var request = (SuperBillRequest)model;
            var existingDetails = _repositoryFactory.GetRepository<SuperBill>().Find(specification).Where(x => x.Id == request.id).ToList();
            if (existingDetails.IsNullOrAny())
            {
                superBill = existingDetails.FirstOrDefault();
                _mapper.Map(request, superBill);
                if (await _repositoryFactory.GetRepository<SuperBill>().UpdateAsync(superBill))
                {
                    response = _mapper.Map<SuperBill, SuperBillResponse>(superBill);
                    Log.Information(" SuperBill Updated of {@response}", response);
                }
                else
                {
                    //Failed to Update
                    message = "Failed to Update";
                };
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(response, message),
                Entity = superBill,
                EntityResponse = response
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New SuperBill {@model}", model);

            SuperBillResponse? response = new();
            SuperBill? superBill = new();
            var message = string.Empty;
            expression = v => v.IsDeleted != true;
            var request = (SuperBillRequest)model;
            specification = new BaseSpecification<SuperBill>(expression);
            var existingDetails = await _repositoryFactory.GetRepository<SuperBill>().Find(specification).Where(x => x.Id == request.id).CountAsync();
            if (existingDetails == 0)
            {
                superBill = _mapper.Map<SuperBillRequest, SuperBill>(request);
                await _repositoryFactory.GetRepository<SuperBill>().AddAsync(superBill);
                response = _mapper.Map<SuperBill, SuperBillResponse>(superBill);
                Log.Information(" SuperBill Created of {@response}", response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(response, message),
                Entity = superBill,
                EntityResponse = response
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<SuperBillResponse> Response = new();
            List<SuperBill> superBills = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new SuperBill(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<SuperBill>().CountAsync(expression);
            Log.Information("Superbill count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                superBills = _repositoryFactory.GetRepository<SuperBill>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                Log.Information("List of superBills from Superbill {@superBills}", superBills);

                if (superBills != null)
                {
                    Response = _mapper.Map<List<SuperBill>, List<SuperBillResponse>>(superBills);
                    Log.Information("List of Superbill Response {@Response}", Response);
                    foreach (var response in Response)
                    {

                        // response.ReceivePayments.ToList().ForEach(y => y.Balance =(y.Total - y.PaidAmount));
                        response.ReceivePayments.ToList().ForEach(y =>
                        {
                            y.Balance = (y.Total - y.PaidAmount);
                            y.PaymentStatus = (y.PaymentStatus == ReceivePaymentStatus.PaymentOngoing) ? y.PaymentStatus : (y.Balance > 0 ? (y.Balance < y.Total ? ReceivePaymentStatus.PartiallyPaid : ReceivePaymentStatus.Unpaid) : ReceivePaymentStatus.Paid);
                        });


                        response.User = _repositoryFactory.GetRepository<User>().Find(userSpecification).Where(y => y.Id == response.UserId).Select(y => new UserInfoForChatResponse
                        {
                            UserId = y.Id,
                            FirstName = y.FirstName,
                            MiddleName = y.MiddleName,
                            LastName = y.LastName,
                        }).FirstOrDefault();

                    }


                }
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = superBills,
                EntityResponse = Response
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete State with id {@id}", id);

            SuperBillResponse? response = new();
            SuperBill? superbill = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<SuperBill>(expression);
            var existingDevice = _repositoryFactory.GetRepository<SuperBill>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingDevice.IsNullOrAny())
            {
                superbill = existingDevice?.FirstOrDefault();
                superbill.IsDeleted = true;
                await _repositoryFactory.GetRepository<SuperBill>().UpdateAsync(superbill);
                response = _mapper.Map<SuperBill, SuperBillResponse>(superbill);
                Log.Information("Deleted State response {@response}", response);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }

        #region Private Methods
        private ISpecification<SuperBill> GetSpecification(Expression<Func<SuperBill, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<SuperBill>(expression);

            specification.IncludeExp = p => p.Include(o => o.ReceivePayments).ThenInclude(a => a.RPPayments).ThenInclude(b => b.Payment)
                                             .Include(o => o.ReceivePayments).ThenInclude(o => o.ServicePricingDb);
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