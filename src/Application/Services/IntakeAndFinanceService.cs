using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.IntakeAndFinance;
using Naava.Application.DTO.PatientLeadStatus;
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
    public class IntakeAndFinanceService : IIntakeAndFinanceService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IMapper _mapper;
        private readonly IPatientLeadStatusService _statusService;
        private BaseSpecification<IntakeAndFinance> specification;
        private Expression<Func<IntakeAndFinance, bool>> expression;

        private const string AlreadyExistsStr = "IntakeAndFinance already exists";
        private const string DoesNotExistStr = "IntakeAndFinance does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;
        public IntakeAndFinanceService(IRepositoryFactory repositoryFactory,
            IMapper mapper,
           IPatientLeadStatusService statusService)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _statusService = statusService;
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New IntakeAndFinance {@model}", model);
            IntakeAndFinanceResponse? intakeAndFinanceResponse = new();
            IntakeAndFinance? intakeAndFinance = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var intakeAndFinanceRequest = (IntakeAndFinanceRequest)model;
            PatientLeadStatusRequest statusRequest = new();
            specification = new BaseSpecification<IntakeAndFinance>(expression);
            var existingIntake = await _repositoryFactory.GetRepository<IntakeAndFinance>().Find(specification).Where(x => x.Id == intakeAndFinanceRequest.id).CountAsync();
            if (existingIntake == 0)
            {
                intakeAndFinance = _mapper.Map<IntakeAndFinanceRequest, IntakeAndFinance>(intakeAndFinanceRequest);
                await _repositoryFactory.GetRepository<IntakeAndFinance>().AddAsync(intakeAndFinance);

                if (intakeAndFinance.Channel == ChannelTypeEnum.Website || intakeAndFinance.Channel == ChannelTypeEnum.ByCall)
                {
                    statusRequest.Status = PatientLeadStatusEnum.Hot;
                    Log.Information("Patient Lead Status {@statusRequest}", statusRequest);
                }
                if (intakeAndFinance.Channel == ChannelTypeEnum.Referral)
                {
                    statusRequest.Status = PatientLeadStatusEnum.Warm;
                    Log.Information("Patient Lead Status {@statusRequest}", statusRequest);
                }
                if (intakeAndFinance.InsuranceStatus == "Denied" || intakeAndFinance.Channel == ChannelTypeEnum.ContactUs)
                {
                    statusRequest.Status = PatientLeadStatusEnum.Cold;
                    Log.Information("Patient Lead Status {@statusRequest}", statusRequest);
                }
                statusRequest.UserId = intakeAndFinance.UserId;
                statusRequest.isActive = true;
                await _statusService.UpsertAsync(statusRequest);
                intakeAndFinanceResponse = _mapper.Map<IntakeAndFinance, IntakeAndFinanceResponse>
                     (intakeAndFinance);
                Log.Information(" Created Intake and Finance of {@intakeAndFinanceResponse}", intakeAndFinanceResponse);
            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(intakeAndFinanceResponse, message),
                Entity = intakeAndFinance,
                EntityResponse = intakeAndFinanceResponse
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<IntakeAndFinanceResponse> intakeAndFinanceResponse = new();
            List<IntakeAndFinance> intakeAndFinance = new();
            expression = v => v.IsDeleted != true;

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new IntakeAndFinance(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<IntakeAndFinance>().CountAsync(expression);
            Log.Information("Intake And Finance Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                intakeAndFinance = _repositoryFactory.GetRepository<IntakeAndFinance>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (intakeAndFinance != null)
                {
                    intakeAndFinanceResponse = _mapper.Map<List<IntakeAndFinance>, List<IntakeAndFinanceResponse>>(intakeAndFinance);
                    Log.Information("List of Intake And Finance Response  {@intakeAndFinanceResponse}", intakeAndFinanceResponse);
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(intakeAndFinanceResponse, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = intakeAndFinance,
                EntityResponse = intakeAndFinanceResponse
            };
        }

        public async Task<EntityResponseModel> UpdateAsync(IAuditableRequest model)
        {
            Log.Information($"Update the IntakeAndFinance: {model}");

            IntakeAndFinanceResponse? intakeAndFinanceResponse = new();
            IntakeAndFinance? intakeAndFinance = new();
            var message = string.Empty;
            expression = v => v.IsDeleted != true;
            PatientLeadStatusRequest statusRequest = new();
            IntakeAndFinanceRequest intakeAndFinanceRequest = (IntakeAndFinanceRequest)model;
            specification = new BaseSpecification<IntakeAndFinance>(expression);
            var existingDetail = _repositoryFactory.GetRepository<IntakeAndFinance>().Find(specification).Where(x => x.Id == intakeAndFinanceRequest.id).ToList();

            if (existingDetail.IsNullOrAny())
            {
                intakeAndFinance = existingDetail.FirstOrDefault();
                _mapper.Map(intakeAndFinanceRequest, intakeAndFinance);
                if (await _repositoryFactory.GetRepository<IntakeAndFinance>().UpdateAsync(intakeAndFinance))
                {

                    if (intakeAndFinance.InsuranceStatus == "Denied")
                    {
                        statusRequest.Status = PatientLeadStatusEnum.Cold;
                    }
                    statusRequest.UserId = intakeAndFinance.UserId;
                    await _statusService.UpsertAsync(statusRequest);
                    intakeAndFinanceResponse = _mapper.Map<IntakeAndFinance, IntakeAndFinanceResponse>(intakeAndFinance);
                    Log.Information(" Updated IntakeAndFinance Response {@Response}", intakeAndFinanceResponse);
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
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(intakeAndFinanceResponse, message),
                Entity = intakeAndFinance,
                EntityResponse = intakeAndFinanceResponse
            };
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        #region Private Methods
        private ISpecification<IntakeAndFinance> GetSpecification(Expression<Func<IntakeAndFinance, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<IntakeAndFinance>(expression);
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
