using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.InvoicePayment;
using Naava.Application.DTO.ReceiveInvoicePayment;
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
    public class InvoicePaymentService : IInvoicePaymentService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IReceiveInvoicePaymentService _receiveInvoicePaymentService;
        private readonly IReceivePaymentService _receivePaymentService;
        private BaseSpecification<InvoicePayment> specification;
        private Expression<Func<InvoicePayment, bool>> expression;
        private BaseSpecification<ReceivePayment> recieveSpecification;
        private Expression<Func<ReceivePayment, bool>> recieveExpression;
        private const string AlreadyExistsStr = "InvoicePayment already exists";
        private const string DoesNotExistStr = "InvoicePayment does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public InvoicePaymentService(
            IRepositoryFactory repositoryFactory, IReceivePaymentService receivePaymentService,
            IMapper mapper, IReceiveInvoicePaymentService receiveInvoicePaymentService,
            IHttpContextAccessor httpContextAccessor)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _receiveInvoicePaymentService = receiveInvoicePaymentService;
            _receivePaymentService = receivePaymentService;
            _httpContextAccessor = httpContextAccessor;
            recieveExpression = v => v.IsDeleted != true;
            recieveSpecification = new BaseSpecification<ReceivePayment>(recieveExpression);
        }
        public async Task<EntityResponseModel> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update InvoicePayment {@model}", model);
            InvoicePaymentResponse? response = new();
            InvoicePayment? invoicePayment = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            InvoicePaymentRequest request = (InvoicePaymentRequest)model;
            specification = new BaseSpecification<InvoicePayment>(expression);
            var existingInvoice = _repositoryFactory.GetRepository<InvoicePayment>().Find(specification).Where(x => x.Id == request.id).ToList();

            if (existingInvoice.IsNullOrAny())
            {
                invoicePayment = existingInvoice?.FirstOrDefault();
                _mapper.Map(request, invoicePayment);
                if (await _repositoryFactory.GetRepository<InvoicePayment>().UpdateAsync(invoicePayment))
                {
                    response = _mapper.Map<InvoicePayment, InvoicePaymentResponse>(invoicePayment);
                    Log.Information(" Updated InvoicePayment Response {@response}", response);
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
                Entity = invoicePayment,
                EntityResponse = response
            };
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New InvoicePayment {@model}", model);
            InvoicePaymentResponse? response = new();
            InvoicePayment? invoicePayment = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var request = (InvoicePaymentRequest)model;
            specification = new BaseSpecification<InvoicePayment>(expression);
            var existingInvoice = await _repositoryFactory.GetRepository<InvoicePayment>().Find(specification).Where(x => x.Id == request.id).CountAsync();
            if (existingInvoice == 0)
            {
                invoicePayment = _mapper.Map<InvoicePaymentRequest, InvoicePayment>(request);
                await _repositoryFactory.GetRepository<InvoicePayment>().AddAsync(invoicePayment);

                var receivelist = _repositoryFactory.GetRepository<ReceivePayment>().Find(recieveExpression).Where(x => x.UserId == invoicePayment.UserId).ToList();
                Log.Information(" InvoicePayment Created of {@receivelist}", receivelist.FirstOrDefault());

                foreach (var item1 in receivelist)
                {
                    var receiveInvoicePayments = (List<ReceiveInvoicePayment>?)(await _receiveInvoicePaymentService.GetAsync(FilterConditionHelper.GetInstance().GetFilterCondition("ReceivePaymentId", item1.Id.ToString()))).Entity;

                    if (!receiveInvoicePayments.IsNullOrAny())
                    {
                        ReceiveInvoicePaymentRequest receiveInvoicePaymentRequest = new ReceiveInvoicePaymentRequest
                        {
                            InvoicePaymentId = invoicePayment.Id,
                            ReceivePaymentId = item1.Id,
                            SuperBillId = item1.SuperBillId.HasValue ? (int)item1.SuperBillId : null
                        };
                        await _receiveInvoicePaymentService.CreateAsync(receiveInvoicePaymentRequest);
                    }
                }
                response = _mapper.Map<InvoicePayment, InvoicePaymentResponse>(invoicePayment);
                Log.Information("  Created InvoicePayment Response {@response}", response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(response, message),
                Entity = invoicePayment,
                EntityResponse = response
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<InvoicePaymentResponse> responses = new();
            List<InvoicePayment> invoicePayments = new();
            expression = v => v.IsDeleted != true;

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new InvoicePayment(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<InvoicePayment>().CountAsync(expression);
            Log.Information("Invoice Payment Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                invoicePayments = _repositoryFactory.GetRepository<InvoicePayment>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (invoicePayments != null)
                {
                    responses = _mapper.Map<List<InvoicePayment>, List<InvoicePaymentResponse>>(invoicePayments);
                    Log.Information("List of Invoice Payment Response {@responses}", responses);
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(responses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = invoicePayments,
                EntityResponse = responses
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("Delete FeedBack with id {@id}", id);

            InvoicePaymentResponse? response = new();
            InvoicePayment? invoice = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<InvoicePayment>(expression);
            var existingInvoice = _repositoryFactory.GetRepository<InvoicePayment>().Find(specification).Where(x => x.Id == id).ToList();

            if (existingInvoice.IsNullOrAny())
            {
                invoice = existingInvoice?.FirstOrDefault();
                invoice.IsDeleted = true;
                await _repositoryFactory.GetRepository<InvoicePayment>().UpdateAsync(invoice);

                response = _mapper.Map<InvoicePayment, InvoicePaymentResponse>(invoice);
                Log.Information("Deleted FeedBack to check the Response {@response}", response);

            }
            else
            {
                message = DoesNotExistStr;
            }
            return true;
        }
        #region Private Methods
        private ISpecification<InvoicePayment> GetSpecification(Expression<Func<InvoicePayment, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<InvoicePayment>(expression);
            //  specification.IncludeExp = p => p.Include(o => o.ReceivePayment).Include(o=>o.CareSchedules);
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
