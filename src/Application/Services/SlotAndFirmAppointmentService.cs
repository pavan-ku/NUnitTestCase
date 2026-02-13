using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.SlotAndFirmAppointment;
using Naava.Application.Helpers;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.Core.Entities;
using Naava.Infrastructure.Repository.Interfaces;
using Naava.Infrastructure.Specifications;
using Naava.Infrastructure.Specifications.Interfaces;
using System.Linq.Expressions;

namespace Naava.Application.Services
{
    public class SlotAndFirmAppointmentService : ISlotAndFirmAppointmentService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IUserService _UserService;
        private readonly IMapper _mapper;
        private readonly ILogger<SlotAndFirmAppointmentService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;

        private const string AlreadyExistsStr = "SlotAndFirmAppointment already exists";
        private const string DoesNotExistStr = "SlotAndFirmAppointment does not exist";
        private const string idStr = "id";
        private int pageSize = 10;
        private int pageNumber = 0;
        public SlotAndFirmAppointmentService(IRepositoryFactory repositoryFactory,
             IMapper mapper,
             ILogger<SlotAndFirmAppointmentService> logger,
             IUserService UserService,
             IHttpContextAccessor httpContextAccessor)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _logger = logger;
            _UserService = UserService;
            _httpContextAccessor = httpContextAccessor;

        }

        private ISpecification<SlotAndFirmAppointment> GetSpecification(Expression<Func<SlotAndFirmAppointment, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            if (expression == null)
                expression = v => v.IsDeleted != true;
            BaseSpecification<SlotAndFirmAppointment> specification = new BaseSpecification<SlotAndFirmAppointment>(expression);
            specification.IncludeExp = p => p.Include(o => o.AppointmentSlots);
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
            _logger.LogInformation("Create SlotAndFirmAppointment {@model}", model);

            SlotAndFirmAppointmentResponse? slotAndFirmAppointmentResponse = new();
            SlotAndFirmAppointment? slotAndFirmAppointment = new();
            var message = string.Empty;
            var slotAndFirmAppointmentRequest = (SlotAndFirmAppointmentRequest)model;
            var existingDetails = (List<SlotAndFirmAppointment>?)(await GetAsync(FilterConditionHelper.GetInstance().GetFilterCondition(idStr, slotAndFirmAppointmentRequest.id.ToString())))?.Entity;
            if (!existingDetails.IsNullOrAny())
            {
                slotAndFirmAppointment = _mapper.Map<SlotAndFirmAppointmentRequest, SlotAndFirmAppointment>(slotAndFirmAppointmentRequest);
                await _repositoryFactory.GetRepository<SlotAndFirmAppointment>().AddAsync(slotAndFirmAppointment);
                slotAndFirmAppointmentResponse = _mapper.Map<SlotAndFirmAppointment, SlotAndFirmAppointmentResponse>(slotAndFirmAppointment);
                _logger.LogInformation(" SlotAndFirmAppointment Created of {@model}", slotAndFirmAppointmentResponse);

            }
            else
            {
                message = AlreadyExistsStr;
            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(slotAndFirmAppointmentResponse, message),
                Entity = slotAndFirmAppointment,
                EntityResponse = slotAndFirmAppointmentResponse
            };

            return entityResponseModel;
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<SlotAndFirmAppointmentResponse> slotAndFirmAppointmentResponse = new();
            List<SlotAndFirmAppointment> slotAndFirmAppointment = new();
            Expression<Func<SlotAndFirmAppointment, bool>> expression = v => v.IsDeleted != true;
            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new SlotAndFirmAppointment(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<SlotAndFirmAppointment>().CountAsync(expression);
            _logger.LogInformation($"Count: {count}");

            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                slotAndFirmAppointment = _repositoryFactory.GetRepository<SlotAndFirmAppointment>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();
                _logger.LogInformation("get SlotAndFirmAppointment", slotAndFirmAppointment);


                if (slotAndFirmAppointment != null)
                {
                    slotAndFirmAppointmentResponse = _mapper.Map<List<SlotAndFirmAppointment>, List<SlotAndFirmAppointmentResponse>>(slotAndFirmAppointment);
                    _logger.LogInformation("get SlotAndFirmAppointment Reponses", slotAndFirmAppointmentResponse);
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(slotAndFirmAppointmentResponse, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = slotAndFirmAppointment,
                EntityResponse = slotAndFirmAppointmentResponse
            };
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            _logger.LogInformation("Update SlotAndFirmAppointment {@model}", model);
            SlotAndFirmAppointmentResponse slotAndFirmAppointmentResponse = null;
            SlotAndFirmAppointment slotAndFirmAppointment = null;
            var message = string.Empty;
            SlotAndFirmAppointmentRequest slotAndFirmAppointmentRequest = (SlotAndFirmAppointmentRequest)model;

            var existingDevice = (List<SlotAndFirmAppointment>?)(await GetAsync(FilterConditionHelper.GetInstance().GetFilterCondition(idStr, slotAndFirmAppointmentRequest.id.ToString()))).Entity;

            if (existingDevice.IsNullOrAny())
            {
                slotAndFirmAppointment = existingDevice.FirstOrDefault();
                _mapper.Map(slotAndFirmAppointmentRequest, slotAndFirmAppointment);
                if (await _repositoryFactory.GetRepository<SlotAndFirmAppointment>().UpdateAsync(slotAndFirmAppointment))
                {
                    slotAndFirmAppointmentResponse = _mapper.Map<SlotAndFirmAppointment, SlotAndFirmAppointmentResponse>(slotAndFirmAppointment);
                    _logger.LogInformation("Updated SlotAndFirmAppointment Response {@slotAndFirmAppointmentResponse}", slotAndFirmAppointmentResponse);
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
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(slotAndFirmAppointmentResponse, message),
                Entity = slotAndFirmAppointment,
                EntityResponse = slotAndFirmAppointmentResponse
            };
        }
    }
}
