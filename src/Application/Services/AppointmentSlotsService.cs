using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Naava.Application.DTO.AppointmentSlots;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.AzureFunction;
using Naava.Application.DTO.EntityResponse;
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
using System.Security.Claims;

namespace Naava.Application.Services
{
    public class AppointmentSlotsService : IAppointmentSlotsService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private IHttpContextAccessor _httpContextAccessor;
        public readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
        private readonly IUserService _userService;
        private BaseSpecification<AppointmentSlots> specification;
        private Expression<Func<AppointmentSlots, bool>> expression;
        private BaseSpecification<User> userSpecification;
        private Expression<Func<User, bool>> userExpression;
        public readonly HttpClient _httpClient;

        private const string AlreadyExistsStr = "AppointmentSlots  already exists";
        private const string DoesNotExistStr = "AppointmentSlots  does not exist";

        private int pageSize = 10;
        private int pageNumber = 0;

        public AppointmentSlotsService(IRepositoryFactory repositoryFactory,
            IMapper mapper, IConfiguration configuration, IHttpContextAccessor httpContextAccessor,
            IUserService userService, HttpClient httpClient)
        {
            _repositoryFactory = repositoryFactory;
            _mapper = mapper;
            _userService = userService;
            _httpContextAccessor = httpContextAccessor;
            _configuration = configuration;
            _httpClient = httpClient;
            expression = v => v.IsDeleted != true;
            userExpression = v => v.IsDeleted != true;
            userSpecification = new BaseSpecification<User>(userExpression);
            specification = new BaseSpecification<AppointmentSlots>(expression);
        }

        public async Task<EntityResponseModel?> UpdateAsync(IAuditableRequest model)
        {
            Log.Information("Reshedule Solts {@model}", model);
            AppointmentSlotsResponse response = new();
            AppointmentSlots appslots = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            AppointmentSlotsRequest request = (AppointmentSlotsRequest)model;
            specification = new BaseSpecification<AppointmentSlots>(expression);
            var existingslot = _repositoryFactory.GetRepository<AppointmentSlots>().Find(specification).Where(x => x.Id == request.id).ToList();
            if (existingslot.IsNullOrAny())
            {
                appslots = existingslot.FirstOrDefault();
                _mapper.Map(request, appslots);
                await _repositoryFactory.GetRepository<AppointmentSlots>().UpdateAsync(appslots);

                response = _mapper.Map<AppointmentSlots, AppointmentSlotsResponse>(appslots);
                Log.Information("Updated AppointmentSlots Response {@Response}", response);
            }
            else
            {
                message = DoesNotExistStr;
            }
            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(response, message),
                Entity = appslots,
                EntityResponse = response
            };
        }

        public async Task<EntityResponseModel?> CreateAsync(IAuditableRequest model)
        {
            Log.Information("Create New Slots {@model}", model);
            AppointmentSlotsResponse? response = new();
            AppointmentSlots appointment = new();
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            var appointmentSlots = (AppointmentSlotsRequest)model;

            var existingslots = await _repositoryFactory.GetRepository<AppointmentSlots>().Find(specification)
                .Where(x => x.DoctorId == appointmentSlots.DoctorId &&
                x.LocationId == appointmentSlots.LocationId &&
                x.SlotDate == appointmentSlots.SlotDate &&
                x.StartTime == appointmentSlots.StartTime).CountAsync();
            var existingUser = _repositoryFactory.GetRepository<User>().Find(userSpecification).Where(u => u.Id == appointmentSlots.DoctorId).ToList();
            if (!existingUser.IsNullOrAny())
            {
                message = "Enter Valid DocctorId ";
            }
            else
            {
                if (existingslots == 0)
                {
                    appointmentSlots.Status = AppointmentStatusEnum.Available;
                    appointment = _mapper.Map<AppointmentSlotsRequest, AppointmentSlots>(appointmentSlots);
                    await _repositoryFactory.GetRepository<AppointmentSlots>().AddAsync(appointment);
                    response = _mapper.Map<AppointmentSlots, AppointmentSlotsResponse>(appointment);
                    Log.Information("AppointmentSlots created of  {@response}", response);
                }
                else
                {
                    message = "Slot is Exist";
                }


            }

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(response, message),
                Entity = appointment,
                EntityResponse = response
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> CreateCustomSlotsAsync(IAuditableRequest model)
        {
            List<AppointmentSlotsResponse> responses = new();
            List<AppointmentSlots> appointmentList = new List<AppointmentSlots>();
            var customSlotsRequest = (CustomAppointmentSlotsRequest)model;
            var message = string.Empty;

            TimeSpan TotalDays = customSlotsRequest.EndDate.Date - customSlotsRequest.StartDate.Date;

            for (int i = 0; i <= TotalDays.Days; i++)
            {
                if (Array.Exists(customSlotsRequest.DaysOfWeek, d => d == customSlotsRequest.StartDate.DayOfWeek))
                {
                    var slotStartTime = customSlotsRequest.StartTime;
                    AppointmentSlots appointmentSlots = new();
                    appointmentSlots.SlotName = customSlotsRequest.SlotName;
                    appointmentSlots.SlotDate = DateOnly.FromDateTime(customSlotsRequest.StartDate);
                    appointmentSlots.DoctorId = customSlotsRequest.DoctorId;
                    appointmentSlots.LocationId = customSlotsRequest.LocationId;
                    appointmentSlots.Status = AppointmentStatusEnum.Available;
                    appointmentSlots.SlotType = customSlotsRequest.SlotType;
                    appointmentSlots.IsActive = true;
                    var noOfSlot = (customSlotsRequest.EndTime - customSlotsRequest.StartTime);
                    int noOfSlots = (int)(noOfSlot.TotalMinutes / customSlotsRequest.Duration);
                    for (int j = 0; j < noOfSlots; j++)
                    {
                        appointmentSlots.StartTime = slotStartTime;
                        appointmentSlots.EndTime = slotStartTime.AddMinutes(customSlotsRequest.Duration);
                        if (appointmentSlots.EndTime <= customSlotsRequest.EndTime)
                        {
                            appointmentSlots.Id = 0;
                            await _repositoryFactory.GetRepository<AppointmentSlots>().AddAsync(appointmentSlots);
                            appointmentList.Add(appointmentSlots);
                            slotStartTime = appointmentSlots.EndTime;
                        }
                    }
                }
                customSlotsRequest.StartDate = customSlotsRequest.StartDate.AddDays(1);
            }

            responses = _mapper.Map(appointmentList, responses);

            var entityResponseModel = new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(responses, message),
                Entity = appointmentList,
                EntityResponse = responses
            };
            return entityResponseModel;
        }

        public async Task<EntityResponseModel?> GetAsync(FilterCondition? filterCondition = null)
        {
            List<AppointmentSlotsResponse> responses = new();
            List<AppointmentSlots> appointmentSlots = new();
            expression = v => v.IsDeleted != true;

            var sortField = "none";
            var sortOrder = 1;
            if (filterCondition != null)
            {
                sortField = filterCondition.SortField;
                sortOrder = filterCondition.SortOrder;
                pageNumber = filterCondition.PageNumber;
                pageSize = filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new AppointmentSlots(), filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<AppointmentSlots>().CountAsync(expression);
            Log.Information("AppointmentSlots Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                appointmentSlots = _repositoryFactory.GetRepository<AppointmentSlots>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (appointmentSlots != null)
                {
                    responses = _mapper.Map<List<AppointmentSlots>, List<AppointmentSlotsResponse>>(appointmentSlots);
                    Log.Information("List of AppointmentSlots, Responses {@responses}", responses);
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(responses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = appointmentSlots,
                EntityResponse = responses
            };
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<EntityResponseModel?> AppointmentSlotTimeTriggerAsync(IAuditableRequest model)
        {
            List<AppointmentSlotsResponse> appointmentSlotResponse = new();
            List<AppointmentSlots> appointmentSlots = new();
            var message = string.Empty;
            TenantIdRequest tenantIdRequest = (TenantIdRequest)model;
            Log.Information("Checking active payments ", tenantIdRequest.TenantId);

            if (_httpContextAccessor.HttpContext != null)
            {
                if (string.IsNullOrEmpty(_httpContextAccessor.HttpContext.User.FindFirst("connectionString")?.Value!))
                {
                    var userId = new Guid(_httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

                    _httpContextAccessor = await new JWTHelper(_configuration, _repositoryFactory).GetHttpContextAccessor(_httpContextAccessor, userId, tenantIdRequest.TenantId);
                }
            }
            var filteredSlots = _repositoryFactory.GetRepository<AppointmentSlots>().Find(specification).Where(a => a.Status == AppointmentStatusEnum.Selected).ToList();
            if (filteredSlots.Count > 0)
            {
                foreach (var selectedSlot in filteredSlots)
                {
                    if ((DateTime.UtcNow - selectedSlot.UpdatedDate) > TimeSpan.FromMinutes(10))
                    {
                        selectedSlot.Status = AppointmentStatusEnum.Available;
                        await _repositoryFactory.GetRepository<AppointmentSlots>().UpdateAsync(selectedSlot);
                    };

                    appointmentSlotResponse = _mapper.Map(appointmentSlots, appointmentSlotResponse);
                }
            }
            else
            {
                message = ("Appointment Slot Selected is Not Present !!");
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(appointmentSlotResponse, message),
                Entity = appointmentSlots,
                EntityResponse = appointmentSlotResponse
            };
        }

        public async Task<EntityResponseModel> GetForVAAsync(IAuditableRequest model)
        {
            List<AppointmentSlotsResponse> responses = new();
            List<AppointmentSlots> appointmentSlots = new();
            TenantIdRequest request = (TenantIdRequest)model;
            expression = v => v.IsDeleted != true;
            Expression<Func<User, bool>> userExpression = v => v.IsDeleted != true;
            BaseSpecification<User> userSpecification = new BaseSpecification<User>(userExpression);
            var users = _repositoryFactory.GetRepository<User>().Find(userSpecification).Where(a => a.Email == "Nickol1@gmail.com").FirstOrDefault();
            if (_httpContextAccessor.HttpContext != null)
            {
                if (string.IsNullOrEmpty(_httpContextAccessor.HttpContext.User.FindFirst("connectionString")?.Value!))
                {
                    _httpContextAccessor = await new JWTHelper(_configuration, _repositoryFactory).GetHttpContextAccessor(_httpContextAccessor, (Guid)users.Id, request.TenantId);
                }
            }

            var sortField = "none";
            var sortOrder = 1;
            if (request.filterCondition != null)
            {
                sortField = request.filterCondition.SortField;
                sortOrder = request.filterCondition.SortOrder;
                pageNumber = request.filterCondition.PageNumber;
                pageSize = request.filterCondition.PageSize;

                expression = expression.GetExpressionFromProperties(new AppointmentSlots(), request.filterCondition);
            }
            int count = await _repositoryFactory.GetRepository<AppointmentSlots>().CountAsync(expression);
            Log.Information("AppointmentSlots Count {@Count}", count);
            var _pages = Math.Round(count / (double)pageSize, MidpointRounding.ToPositiveInfinity);
            if (count != 0)
            {
                appointmentSlots = _repositoryFactory.GetRepository<AppointmentSlots>().Find(GetSpecification(expression, sortField, sortOrder)).ToList();

                if (appointmentSlots != null)
                {
                    responses = _mapper.Map<List<AppointmentSlots>, List<AppointmentSlotsResponse>>(appointmentSlots);
                    Log.Information("List of AppointmentSlots, Responses {@responses}", responses);
                }
            }

            return new EntityResponseModel
            {
                APIResponse = APIResponseHelper.Getinstance().ConvertToAPIResponse(responses, string.Empty, Convert.ToInt32(_pages), Convert.ToInt32(count)),
                Entity = appointmentSlots,
                EntityResponse = responses
            };
        }

        public async Task<EntityResponseModel> UpdateForVAAsync(IAuditableRequest model)
        {
            Log.Information("Reschedule Slots {@model}", model);
            AppointmentSlotsResponse response = new();
            AppointmentSlots appslots = new();
            AppointmentSlotsUpdateForVARequest request = (AppointmentSlotsUpdateForVARequest)model;
            expression = v => v.IsDeleted != true;
            var message = string.Empty;
            specification = new BaseSpecification<AppointmentSlots>(expression);
            Expression<Func<User, bool>> userExpression = v => v.IsDeleted != true;
            BaseSpecification<User> userSpecification = new BaseSpecification<User>(userExpression);
            var users = _repositoryFactory.GetRepository<User>().Find(userSpecification).Where(a => a.Email == "Nickol1@gmail.com").FirstOrDefault();
            if (_httpContextAccessor.HttpContext != null)
            {
                if (string.IsNullOrEmpty(_httpContextAccessor.HttpContext.User.FindFirst("connectionString")?.Value!))
                {
                    _httpContextAccessor = await new JWTHelper(_configuration, _repositoryFactory).GetHttpContextAccessor(_httpContextAccessor, (Guid)users.Id, request.TenantId);
                }
            }
            var existingslot = _repositoryFactory.GetRepository<AppointmentSlots>().Find(specification).Where(x => x.Id == request.id).ToList();
            if (existingslot.IsNullOrAny())
            {
                appslots = existingslot.FirstOrDefault();
                appslots.Status = AppointmentStatusEnum.Selected;
                if (await _repositoryFactory.GetRepository<AppointmentSlots>().UpdateAsync(appslots))
                {
                    response = _mapper.Map<AppointmentSlots, AppointmentSlotsResponse>(appslots);
                    Log.Information("Updated AppointmentSlots Response {@Response}", response);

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
                Entity = appslots,
                EntityResponse = response
            };
        }
        #region Private Methods
        private ISpecification<AppointmentSlots> GetSpecification(Expression<Func<AppointmentSlots, bool>> expression = null, string sortField = "none", int sortOrder = -1)
        {
            specification = new BaseSpecification<AppointmentSlots>(expression);
            //   specification.IncludeExp = p => p.Include(o => o.Address);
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
