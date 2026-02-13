using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.CareSchedule;
using Naava.Application.DTO.EntityResponse;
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
    public class ReceiveInvoicePaymentService : IReceiveInvoicePaymentService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly ICareScheduleService _careScheduleService;
        private BaseSpecification<ReceiveInvoicePayment> specification;
        private Expression<Func<ReceiveInvoicePayment, bool>> expression;

        private const string AlreadyExistsStr = "ReceiveInvoicePayment already exists";
        private const string DoesNotExistStr = "ReceiveInvoicePayment does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public ReceiveInvoicePaymentService(IRepositoryFactory repositoryFactory,
            IMapper mapper,
            ICareScheduleService careScheduleService)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _careScheduleService = careScheduleService;
            _careScheduleService = careScheduleService;
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Update InvoicePayment {@model}", model);
            ReceiveInvoicePaymentResponse? response = new();
            ReceiveInvoicePayment? invoicePayment = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            ReceiveInvoicePaymentRequest request = (ReceiveInvoicePaymentRequest)model;
            specification = new BaseSpecification<ReceiveInvoicePayment>(expression);
            var existingDetails = _repositoryFactory.GetRepository<ReceiveInvoicePayment>().Find(specification).Where(x => x.Id == request.id).ToList();

            if (existingDetails.IsNullOrAny())
            {
                invoicePayment = existingDetails?.FirstOrDefault();
                _mapper.Map(request, invoicePayment);
                if (await _repositoryFactory.GetRepository<ReceiveInvoicePayment>().UpdateAsync(invoicePayment))
                {
                    response = _mapper.Map<ReceiveInvoicePayment, ReceiveInvoicePaymentResponse>(invoicePayment);
                    Log.Information("Updated InvoicePayment response  {@response}", response);
                }
                else
                {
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
            Log.Information("Create New ReceiveInvoicePayment {@model}", model);

            ReceiveInvoicePaymentResponse? response = new();
            ReceiveInvoicePayment? receiveInvoicePayment = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var receiveInvoicePaymentRequest = (ReceiveInvoicePaymentRequest)model;
            specification = new BaseSpecification<ReceiveInvoicePayment>(expression);
            var existingDetails = await _repositoryFactory.GetRepository<ReceiveInvoicePayment>().Find(specification).Where(x => x.Id == receiveInvoicePaymentRequest.id).CountAsync();
            if (existingDetails == 0)
            {
                receiveInvoicePayment = _mapper.Map<ReceiveInvoicePaymentRequest, ReceiveInvoicePayment>(receiveInvoicePaymentRequest);
                await _repositoryFactory.GetRepository<ReceiveInvoicePayment>().AddAsync(receiveInvoicePayment);

                response = _mapper.Map<ReceiveInvoicePayment, ReceiveInvoicePaymentResponse>(receiveInvoicePayment);
                Log.Information("ReceiveInvoicePayment created of {@response}", response);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(response, message),
                Entity = receiveInvoicePayment,
                EntityResponse = response
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<ReceiveInvoicePaymentResponse> responses = new();
            List<ReceiveInvoicePayment> receiveInvoicePayments = new();
            expression = v => v.IsDeleted != true;

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new ReceiveInvoicePayment(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<ReceiveInvoicePayment>().CountAsync(expression);
            Log.Information("ReceiveInvoicePayment count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                receiveInvoicePayments = _repositoryFactory.GetRepository<ReceiveInvoicePayment>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                Log.Information("List of receiveInvoicePayments in ReceiveInvoicePayment{@receiveInvoicePayments}", receiveInvoicePayments.FirstOrDefault());

                if (receiveInvoicePayments != null)
                {
                    responses = _mapper.Map<List<ReceiveInvoicePayment>, List<ReceiveInvoicePaymentResponse>>(receiveInvoicePayments);
                    Log.Information("List of ReceiveInvoicePayment responses{@responses}", responses.FirstOrDefault());
                    decimal total = 0; // Declare total variable here

                    foreach (var response in responses)
                    {
                        var careshedule = (List<CareScheduleResponse>)(await _careScheduleService.GetAsync(FilterConditionHelper.GetInstance().GetFilterCondition("UserId", response.InvoicePayment.UserId.ToString()))).APIResponse.data;
                        response.CareSchedule = careshedule.FirstOrDefault();

                        response.InvoiceResponse = new();
                        response.InvoiceResponse.PatientResposblity = response.ReceivePayment.Amount - response.InvoicePayment.ProvidedDiscount;
                        response.InvoiceResponse.Payment = response.InvoicePayment.Payment;
                        response.InvoiceResponse.Balance = response.InvoicePayment.Balance;
                        response.InvoiceResponse.ServiceDate = response.CareSchedule.date;
                        response.InvoiceResponse.ProcedureCode = response.CareSchedule.medicalProcedure;
                        response.InvoiceResponse.BilledAmount = response.ReceivePayment.Amount;
                        response.InvoiceResponse.ProvidedDiscount = response.InvoicePayment.ProvidedDiscount;
                        response.InvoiceResponse.Total = response.InvoiceResponse.PatientResposblity;
                        total += (decimal)response.InvoiceResponse.Total;
                    }

                    foreach (var response in responses)
                    {
                        response.InvoiceResponse.Total = (double)total;
                    }
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(responses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = receiveInvoicePayments,
                EntityResponse = responses
            };
        }

        public Task<bool> DeleteAsync(int id)
        {
            Log.Information(" ReceiveInvoicePayment count {@Count}", id);
            throw new NotImplementedException();
        }
        #region Private Methods
        private ISpecification<ReceiveInvoicePayment> GetSpecification(Expression<Func<ReceiveInvoicePayment, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<ReceiveInvoicePayment>(expression);
            specification.IncludeExp = p => p.Include(o => o.ReceivePayment).
            Include(o => o.InvoicePayment);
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
