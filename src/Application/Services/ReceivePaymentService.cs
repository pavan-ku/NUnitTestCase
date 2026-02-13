using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.ReceivePayment;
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
    public class ReceivePaymentService : IReceivePaymentService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly ISuperBillService _superbillservice;
        private BaseSpecification<ReceivePayment> specification;
        private Expression<Func<ReceivePayment, bool>> expression;
        private BaseSpecification<SuperBill> superBillSpecification;
        private Expression<Func<SuperBill, bool>> superBillExpression;

        private const string AlreadyExistsStr = "ReceivePayment already exists";
        private const string DoesNotExistStr = "ReceivePayment does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public ReceivePaymentService(IRepositoryFactory repositoryFactory,
            IMapper mapper, ISuperBillService superBillService)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _superbillservice = superBillService;
        }

        private ISpecification<ReceivePayment> GetSpecification(Expression<Func<ReceivePayment, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<ReceivePayment>(expression);
            specification.IncludeExp = p => p.Include(o => o.SuperBill)
                                             .Include(o => o.ServicePricingDb)
                                             //.Include(r => r.Payments)
                                             .Include(r => r.Products);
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

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest[] models)
        {
            Log.Information("Create New ReceivePayment {@models}", models);
            ReceivedPaymentResponse? Response = new();
            ReceivePayment? receivePayment = new();
            expression = v => v.IsDeleted != true;
            SuperBill? superBill = new();
            var message = string.Empty;
            foreach (var model in models)
            {
                var Request = (ReceivedPaymentRequest)model;
                specification = new BaseSpecification<ReceivePayment>(expression);
                var existingDetails = await _repositoryFactory.GetRepository<ReceivePayment>().Find(specification).Where(x => x.Id == Request.id).CountAsync();
                superBillExpression = v => v.IsDeleted != true;
                superBillSpecification = new BaseSpecification<SuperBill>(superBillExpression);
                var existingSuperbill = _repositoryFactory.GetRepository<SuperBill>().Find(superBillSpecification)
                                                .Where(x => (x.UserId == Request.UserId) &&
                                             (x.IsActive == true)).ToList();
                if (existingDetails == 0)
                {
                    if (!existingSuperbill.IsNullOrAny())
                    {
                        superBill.UserId = Request.UserId;
                        superBill.IsActive = true;
                        await _repositoryFactory.GetRepository<SuperBill>().AddAsync(superBill);
                        // superBill = (SuperBill?)(await _superbillservice.CreateAsync(request))?.Entity;
                    }
                    else
                    {
                        superBill = existingSuperbill.FirstOrDefault();
                    }
                    receivePayment = _mapper.Map<ReceivedPaymentRequest, ReceivePayment>(Request);
                    if (Request.Units != 0)
                    {
                        receivePayment.Total = (double?)(Request.Units * Request.Amount);
                    }
                    else
                    {
                        receivePayment.Total = receivePayment.Amount;

                    }
                    receivePayment.PaidAmount = 0;
                    receivePayment.SuperBillId = superBill?.Id;
                    await _repositoryFactory.GetRepository<ReceivePayment>().AddAsync(receivePayment);
                    Response = _mapper.Map<ReceivePayment, ReceivedPaymentResponse>(receivePayment);
                    Log.Information("ReceivePayment created of {@Response}", Response);


                }
                else
                {
                    message = AlreadyExistsStr;
                }
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = receivePayment,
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
            List<ReceivedPaymentResponse> Response = new();
            List<ReceivePayment> details = new();
            expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new ReceivePayment(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<ReceivePayment>().CountAsync(expression);
            Log.Information("ReceivePayment count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                details = _repositoryFactory.GetRepository<ReceivePayment>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                Log.Information("List of ReceivePayment details {@details}", details.FirstOrDefault());


                if (details != null)
                {
                    Response = _mapper.Map<List<ReceivePayment>, List<ReceivedPaymentResponse>>(details);
                    Log.Information("List of ReceivePayment Response {@Response}", Response.FirstOrDefault());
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
            Log.Information("Update New ReceivePayment {@model}", model);
            ReceivedPaymentResponse? Response = new();
            ReceivePayment? details = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            ReceivedPaymentRequest Request = (ReceivedPaymentRequest)model;
            specification = new BaseSpecification<ReceivePayment>(expression);
            var existingDetails = _repositoryFactory.GetRepository<ReceivePayment>().Find(specification).Where(x => x.Id == Request.id).ToList();

            if (existingDetails == null)
            {
                message = DoesNotExistStr;
                Log.Information("Updating the ReceivePayment message {@message}", message);
            }
            else
            {
                details = existingDetails.FirstOrDefault();
                _mapper.Map(Request, details);
                if (await _repositoryFactory.GetRepository<ReceivePayment>().UpdateAsync(details))
                {
                    Response = _mapper.Map<ReceivePayment, ReceivedPaymentResponse>(details);
                    Log.Information("Updated ReceivePayment Response  {@Response}", Response);
                }
                else
                {
                    //Failed to Update
                    message = "Failed to Update";
                };
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(Response, message),
                Entity = details,
                EntityResponse = Response
            };
        }

        public Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            throw new NotImplementedException();
        }
    }
}
